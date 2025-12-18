
using LabService.Data;
using LabService.Repositories;
using LabService.Repositories.Interfaces;
using LabService.Services;
using LabService.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using FluentValidation;
using FluentValidation.AspNetCore;
using LabService.Validators;
using Microsoft.OpenApi.Models;

namespace LabService
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // === Services ===
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();

            // Swagger + JWT Bearer
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "LabService API",
                    Version = "v1"
                });

                // Định nghĩa scheme Bearer cho JWT
                var securityScheme = new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Description = "Nhập JWT dạng: Bearer {token}",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                };

                c.AddSecurityDefinition("Bearer", securityScheme);

                // Áp dụng yêu cầu bảo mật mặc định cho tất cả endpoint (sẽ bị override nếu không có [Authorize])
                var securityRequirement = new OpenApiSecurityRequirement
                {
                    {
                        securityScheme,
                        Array.Empty<string>()
                    }
                };

                c.AddSecurityRequirement(securityRequirement);
            });

            // === Repositories ===
            builder.Services.AddScoped<IHouseRepository, HouseRepository>();
            builder.Services.AddScoped<ICommentRepository, CommentRepository>();

            // === Services ===
            builder.Services.AddScoped<IAuthServiceClient, AuthServiceClient>();
            builder.Services.AddScoped<IHouseService, HouseService>();
            builder.Services.AddScoped<ICommentService, CommentService>();

            // FluentValidation
            builder.Services.AddFluentValidationAutoValidation();
            builder.Services.AddFluentValidationClientsideAdapters();
            builder.Services.AddValidatorsFromAssemblyContaining<CreateHouseDtoValidator>();

            // HTTP Client để gọi Auth Service
            builder.Services.AddHttpClient("AuthService", client =>
            {
                var authServiceUrl = builder.Configuration["AuthService:BaseUrl"] ?? "https://localhost:7000";
                client.BaseAddress = new Uri(authServiceUrl);
                client.Timeout = TimeSpan.FromSeconds(30);
            });

            var connectionStrings = builder.Configuration.GetSection("ConnectionStrings");

            // Mỗi bảng sử dụng một database riêng biệt:
            // - HousesContext -> FUHF_HousesDB (chứa bảng Houses)
            // - CommentsContext -> FUHF_CommentsDB (chứa bảng Comments)
            builder.Services.AddDbContext<HousesContext>(options =>
                options.UseSqlServer(connectionStrings["HousesConnection"]));

            builder.Services.AddDbContext<CommentsContext>(options =>
                options.UseSqlServer(connectionStrings["CommentsConnection"]));

            // JWT Configuration từ appsettings.json
            var jwtSettings = builder.Configuration.GetSection("JwtSettings");
            var jwtKey = jwtSettings["Key"] ?? throw new InvalidOperationException("JWT Key is not configured.");

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings["Issuer"] ?? "yourapp",
                    ValidAudience = jwtSettings["Audience"] ?? "yourapi",
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtKey)),
                    ClockSkew = TimeSpan.Zero
                };
            });

            builder.Services.AddAuthorization();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            // Seed data
            try
            {
                await DataSeeder.SeedAsync(app.Services);
            }
            catch (Exception ex)
            {
                var logger = app.Services.GetRequiredService<ILogger<Program>>();
                logger.LogError(ex, "An error occurred while seeding the database.");
            }

            app.Run();
        }
    }
}
