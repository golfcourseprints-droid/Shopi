using FluentValidation;
using Shopi.Product.Application.Commands.ProductsCommands;

namespace Shopi.Product.Application.Validators;

public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(p => p.Name)
            .MaximumLength(200).WithMessage("Nome do produto não pode ter mais de 200 caracteres")
            .When(p => p.Name != null);
        RuleFor(p => p.Description)
            .MaximumLength(5000).WithMessage("Descrição do produto não pode ter mais de 5000 caracteres")
            .When(p => p.Description != null);
        RuleFor(p => p.Price)
            .GreaterThan(0).WithMessage("Preço do produto deve ser maior que zero")
            .LessThanOrEqualTo(999999.99m).WithMessage("Preço do produto excede o limite permitido");
        RuleFor(p => p.Quantity)
            .GreaterThanOrEqualTo(0).WithMessage("Quantidade de produtos deve ser maior ou igual a zero")
            .LessThanOrEqualTo(999999).WithMessage("Quantidade excede o limite permitido");
        RuleFor(p => p.Manufacturer)
            .MaximumLength(200).WithMessage("Nome do fabricante não pode ter mais de 200 caracteres")
            .When(p => p.Manufacturer != null);
    }
}
