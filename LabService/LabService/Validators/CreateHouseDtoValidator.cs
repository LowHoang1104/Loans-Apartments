using FluentValidation;
using LabService.Models.DTOs;

namespace LabService.Validators
{
    public class CreateHouseDtoValidator : AbstractValidator<CreateHouseDto>
    {
        public CreateHouseDtoValidator()
        {
            // LanlordID sẽ được gán từ JWT, không cần validate ở đây
            // RuleFor(x => x.LanlordID)
            //     .GreaterThan(0).WithMessage("LanlordID phải lớn hơn 0.");

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Địa chỉ không được để trống.")
                .MaximumLength(255).WithMessage("Địa chỉ không được vượt quá 255 ký tự.");

            RuleFor(x => x.City)
                .NotEmpty().WithMessage("Thành phố không được để trống.")
                .MaximumLength(100).WithMessage("Thành phố không được vượt quá 100 ký tự.");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Giá phải lớn hơn 0.");

            RuleFor(x => x.Area)
                .GreaterThan(0).When(x => x.Area.HasValue)
                .WithMessage("Diện tích phải lớn hơn 0.");

            RuleFor(x => x.Description)
                .MaximumLength(1000).WithMessage("Mô tả không được vượt quá 1000 ký tự.");
        }
    }
}

