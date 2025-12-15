using FluentValidation;
using LabAuth.Models.DTOs;

namespace LabAuth.Validators
{
    public class LoginDtoValidator : AbstractValidator<LoginDto>
    {
        public LoginDtoValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email không được để trống.")
                .EmailAddress().WithMessage("Email không hợp lệ.")
                .MaximumLength(255).WithMessage("Email không được vượt quá 255 ký tự.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Mật khẩu không được để trống.")
                .MaximumLength(100).WithMessage("Mật khẩu không được vượt quá 100 ký tự.");

            RuleFor(x => x.TypeRole)
                .NotEmpty().WithMessage("Vai trò không được để trống.")
                .Must(role => role == "Student" || role == "Lanlord" || role == "Admin")
                .WithMessage("Vai trò phải là Student, Lanlord hoặc Admin.");
        }
    }
}

