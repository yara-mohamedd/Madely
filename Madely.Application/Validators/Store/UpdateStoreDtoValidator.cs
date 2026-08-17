using FluentValidation;
using Madely.Application.DTOs.Store;

namespace Madely.Application.Validators.Store
{
    public class UpdateStoreDtoValidator
        : AbstractValidator<UpdateStoreDto>
    {
        public UpdateStoreDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Description)
                .NotEmpty();
        }
    }
}