using FluentValidation;
using Shopi.Product.Application.Commands.CategoriesCommands;

namespace Shopi.Product.Application.Validators;

public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryCommandValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty().WithMessage("Nome da categoria não pode estar vazio")
            .MaximumLength(100).WithMessage("Nome da categoria não pode ter mais de 100 caracteres");
    }
}
