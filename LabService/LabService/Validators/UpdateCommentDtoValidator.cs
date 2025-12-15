using FluentValidation;
using LabService.Models.DTOs;

namespace LabService.Validators
{
    public class UpdateCommentDtoValidator : AbstractValidator<UpdateCommentDto>
    {
        public UpdateCommentDtoValidator()
        {
            RuleFor(x => x.Rating)
                .InclusiveBetween((byte)1, (byte)5)
                .When(x => x.Rating.HasValue)
                .WithMessage("Đánh giá phải từ 1 đến 5 sao.");

            RuleFor(x => x.Content)
                .NotEmpty().When(x => !string.IsNullOrEmpty(x.Content))
                .WithMessage("Nội dung bình luận không được để trống.")
                .MaximumLength(500).When(x => !string.IsNullOrEmpty(x.Content))
                .WithMessage("Nội dung bình luận không được vượt quá 500 ký tự.");
        }
    }
}

