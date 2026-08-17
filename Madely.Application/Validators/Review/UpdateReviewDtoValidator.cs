using FluentValidation;
using Madely.Application.DTOs.Review;

namespace Madely.Application.Validators.Review
{
    public class UpdateReviewDtoValidator
        : AbstractValidator<UpdateReviewDto>
    {
        public UpdateReviewDtoValidator()
        {
            RuleFor(x => x.Rating)
                .InclusiveBetween(1, 5)
                .WithMessage("Rating must be between 1 and 5.");

            RuleFor(x => x.Comment)
                .NotEmpty()
                .WithMessage("Comment is required.")
                .MaximumLength(1000)
                .WithMessage(
                    "Comment cannot exceed 1000 characters.");
        }
    }
}