using FluentValidation;
using Madely.Application.DTOs.Review;

namespace Madely.Application.Validators.Review
{
    public class CreateReviewDtoValidator
        : AbstractValidator<CreateReviewDto>
    {
        public CreateReviewDtoValidator()
        {
            RuleFor(x => x.ProductId)
                .GreaterThan(0)
                .WithMessage("ProductId must be greater than 0.");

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