using FluentValidation;
using Shopi.Customer.Application.Commands;

namespace Shopi.Customer.API.Validators;

public class UpdateAddressValidator : AbstractValidator<UpdateAddressCommand>
{
    public UpdateAddressValidator()
    {
        RuleFor(a => a.Title)
            .MaximumLength(50).WithMessage("Título não pode ter mais de 50 caracteres")
            .When(a => a.Title != null);
        RuleFor(a => a.Street)
            .MaximumLength(200).WithMessage("Rua não pode ter mais de 200 caracteres")
            .When(a => a.Street != null);
        RuleFor(a => a.State)
            .MaximumLength(3).WithMessage("Estado pode ter no máximo 3 caracteres")
            .When(a => a.State != null);
        RuleFor(a => a.ZipCode)
            .MaximumLength(12).WithMessage("CEP ultrapassa a quantidade de caracteres permitidos")
            .Matches(@"^[\d\-]+$").WithMessage("CEP contém caracteres inválidos")
            .When(a => a.ZipCode != null);
        RuleFor(a => a.City)
            .MaximumLength(100).WithMessage("Cidade não pode ter mais de 100 caracteres")
            .When(a => a.City != null);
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
