using FluentValidation;
using Madely.Application.DTOs.Category;

namespace Madely.Application.Validators.Category
{
    public class UpdateCategoryDtoValidator
        : AbstractValidator<UpdateCategoryDto>
    {
        public UpdateCategoryDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100);
        }
    }
}