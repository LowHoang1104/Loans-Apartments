using Microsoft.AspNetCore.Authentication.JwtBearer;

using LabAuth.Data;

using LabAuth.Repositories;

using LabAuth.Repositories.Interfaces;

using LabAuth.Services;

using LabAuth.Services.Interfaces;

using Microsoft.EntityFrameworkCore;

using Microsoft.IdentityModel.Tokens;

using System.Text;
using FluentValidation;
using FluentValidation.AspNetCore;
using LabAuth.Validators;
using Microsoft.OpenApi.Models;



namespace LabAuth

{

    public class Program

    {

        public static async Task Main(string[] args)

        {

            var builder = WebApplication.CreateBuilder(args);



            builder.Services.AddEndpointsApiExplorer();

            // Swagger + JWT Bearer
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "LabAuth API",
                    Version = "v1"
                });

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

                var securityRequirement = new OpenApiSecurityRequirement
                {
                    {
                        securityScheme,
                        Array.Empty<string>()
                    }
                };

                c.AddSecurityRequirement(securityRequirement);
            });



            var connectionStrings = builder.Configuration.GetSection("ConnectionStrings");



            // DbContext cho Users và Roles tách 2 database

            builder.Services.AddDbContext<UsersContext>(options =>

                options.UseSqlServer(connectionStrings["UsersConnection"]));



            builder.Services.AddDbContext<RolesContext>(options =>

                options.UseSqlServer(connectionStrings["RolesConnection"]));



            builder.Services.AddDbContext<RefeshTokenContext>(options =>

               options.UseSqlServer(connectionStrings["RefeshTokenConnection"]));



            // === 2. Đăng ký Tầng Data Access (Repositories) ===

            builder.Services.AddScoped<IUserRepository, UserRepository>();

            builder.Services.AddScoped<IRoleRepository, RoleRepository>();

            builder.Services.AddTransient<IRefeshTokenRepository, RefeshTokenRepository>();



            // === 3. Đăng ký Tầng Business Logic (Services) ===

            builder.Services.AddScoped<IUserService, UserService>();

            builder.Services.AddScoped<ILanlordService, LanlordService>();

            builder.Services.AddScoped<IAdminService, AdminService>();

            builder.Services.AddScoped<IStaffService, StaffService>();



            // JWT

            var jwt = builder.Configuration.GetSection("JwtSettings");



            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)

            .AddJwtBearer(options =>

            {

                options.TokenValidationParameters = new TokenValidationParameters

                {

                    ValidateIssuer = true,

                    ValidateAudience = true,

                    ValidateLifetime = true,

                    ValidateIssuerSigningKey = true,

                    ValidIssuer = jwt["Issuer"],

                    ValidAudience = jwt["Audience"],

                    IssuerSigningKey = new SymmetricSecurityKey(

                        Encoding.UTF8.GetBytes(jwt["Key"]))


                };

            });



            builder.Services.AddAuthorization();

            builder.Services.AddScoped<ITokenService, TokenService>();



            // FluentValidation

            builder.Services.AddFluentValidationAutoValidation();

            builder.Services.AddFluentValidationClientsideAdapters();

            builder.Services.AddValidatorsFromAssemblyContaining<RegisterDtoValidator>();



            builder.Services.AddControllers();



            var app = builder.Build();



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

