using FluentValidation;
using Madely.Application.DTOs.Store;

namespace Madely.Application.Validators.Store
{
    public class CreateStoreDtoValidator
        : AbstractValidator<CreateStoreDto>
    {
        public CreateStoreDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Store name is required.")
                .MaximumLength(100);

            RuleFor(x => x.Description)
                .NotEmpty()
                .WithMessage("Store description is required.");
        }
    }
}