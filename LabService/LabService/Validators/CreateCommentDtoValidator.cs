using FluentValidation;
using LabService.Models.DTOs;

namespace LabService.Validators
{
    public class CreateCommentDtoValidator : AbstractValidator<CreateCommentDto>
    {
        public CreateCommentDtoValidator()
        {
            // UserID sẽ được gán từ JWT, không cần validate ở đây
            // RuleFor(x => x.UserID)
            //     .GreaterThan(0).WithMessage("UserID phải lớn hơn 0.");

            RuleFor(x => x.HouseID)
                .GreaterThan(0).WithMessage("HouseID phải lớn hơn 0.");

            RuleFor(x => x.Rating)
                .InclusiveBetween((byte)1, (byte)5)
                .WithMessage("Đánh giá phải từ 1 đến 5 sao.");

            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Nội dung bình luận không được để trống.")
                .MaximumLength(500).WithMessage("Nội dung bình luận không được vượt quá 500 ký tự.");
        }
    }
}

