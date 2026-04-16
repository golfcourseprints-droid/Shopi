using FluentValidation;
using Shopi.Product.Application.Commands.ProductsCommands;

namespace Shopi.Product.Application.Validators;

public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(p => p.Name)
            .NotEmpty().WithMessage("Nome do produto não pode estar vazio")
            .MaximumLength(200).WithMessage("Nome do produto não pode ter mais de 200 caracteres");
        RuleFor(p => p.Description)
            .NotEmpty().WithMessage("Descrição do produto não pode estar vazia")
            .MaximumLength(5000).WithMessage("Descrição do produto não pode ter mais de 5000 caracteres");
        RuleFor(p => p.Price)
            .NotNull().WithMessage("Preço do produto não pode estar vazio")
            .GreaterThan(0).WithMessage("Preço do produto deve ser maior que zero")
            .LessThanOrEqualTo(999999.99m).WithMessage("Preço do produto excede o limite permitido");
        RuleFor(p => p.Quantity)
            .GreaterThanOrEqualTo(0).WithMessage("Quantidade de produtos deve ser maior ou igual a zero")
            .LessThanOrEqualTo(999999).WithMessage("Quantidade excede o limite permitido");
        RuleFor(p => p.Manufacturer)
            .NotEmpty().WithMessage("Nome do fabricante do produto não pode estar vazio")
            .MaximumLength(200).WithMessage("Nome do fabricante não pode ter mais de 200 caracteres");
    }
}
