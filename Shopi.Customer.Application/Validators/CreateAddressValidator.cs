using FluentValidation;
using Shopi.Customer.Application.Commands;

namespace Shopi.Customer.API.Validators;

public class CreateAddressValidator : AbstractValidator<CreateAddressCommand>
{
    public CreateAddressValidator()
    {
        RuleFor(a => a.Title)
            .NotEmpty().WithMessage("Título do endereço não pode estar vazio")
            .MaximumLength(50).WithMessage("Título não pode ter mais de 50 caracteres");
        RuleFor(a => a.Street)
            .NotEmpty().WithMessage("Rua não pode estar vazia")
            .MaximumLength(200).WithMessage("Rua não pode ter mais de 200 caracteres");
        RuleFor(a => a.State)
            .NotEmpty().WithMessage("Estado não pode estar vazio")
            .MaximumLength(3).WithMessage("Estado pode ter no máximo 3 caracteres");
        RuleFor(a => a.ZipCode)
            .NotEmpty().WithMessage("CEP não pode estar vazio")
            .MaximumLength(12).WithMessage("CEP ultrapassa a quantidade de caracteres permitidos")
            .Matches(@"^[\d\-]+$").WithMessage("CEP contém caracteres inválidos");
        RuleFor(a => a.City)
            .NotEmpty().WithMessage("Cidade não pode estar vazia")
            .MaximumLength(100).WithMessage("Cidade não pode ter mais de 100 caracteres");
        RuleFor(a => a.District)
            .MaximumLength(100).WithMessage("Bairro não pode ter mais de 100 caracteres")
            .When(a => a.District != null);
        RuleFor(a => a.Complement)
            .MaximumLength(200).WithMessage("Complemento não pode ter mais de 200 caracteres")
            .When(a => a.Complement != null);
        RuleFor(a => a.Number)
            .GreaterThanOrEqualTo(0).WithMessage("Número deve ser positivo")
            .When(a => a.Number != null);
    }
}
