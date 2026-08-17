using FluentValidation;
using Madely.Application.DTOs.Category;

namespace Madely.Application.Validators.Category
{
    public class CreateCategoryDtoValidator
        : AbstractValidator<CreateCategoryDto>
    {
        public CreateCategoryDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Category name is required.")
                .MaximumLength(100);
        }
    }
}