using FluentValidation;
using LabService.Models.DTOs;

namespace LabService.Validators
{
    public class UpdateHouseDtoValidator : AbstractValidator<UpdateHouseDto>
    {
        public UpdateHouseDtoValidator()
        {
            RuleFor(x => x.Address)
                .MaximumLength(255).When(x => !string.IsNullOrEmpty(x.Address))
                .WithMessage("Địa chỉ không được vượt quá 255 ký tự.");

            RuleFor(x => x.City)
                .MaximumLength(100).When(x => !string.IsNullOrEmpty(x.City))
                .WithMessage("Thành phố không được vượt quá 100 ký tự.");

            RuleFor(x => x.Price)
                .GreaterThan(0).When(x => x.Price.HasValue)
                .WithMessage("Giá phải lớn hơn 0.");

            RuleFor(x => x.Area)
                .GreaterThan(0).When(x => x.Area.HasValue)
                .WithMessage("Diện tích phải lớn hơn 0.");

            RuleFor(x => x.Description)
                .MaximumLength(1000).When(x => !string.IsNullOrEmpty(x.Description))
                .WithMessage("Mô tả không được vượt quá 1000 ký tự.");

            RuleFor(x => x.Status)
                .Must(status => status == null || status == "Available" || status == "Rented")
                .WithMessage("Trạng thái phải là 'Available' hoặc 'Rented'.");
        }
    }
}

