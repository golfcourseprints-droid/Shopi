using FluentValidation;
using Shopi.Customer.Application.Commands;

namespace Shopi.Customer.API.Validators;

public class UpdateCustomerValidator : AbstractValidator<UpdateCustomerCommand>
{
    public UpdateCustomerValidator()
    {
        RuleFor(c => c.Email)
            .EmailAddress().WithMessage("Email inválido")
            .MaximumLength(100).WithMessage("Email não pode ter mais de 100 caracteres")
            .When(c => !string.IsNullOrEmpty(c.Email));
        RuleFor(c => c.Name)
            .MinimumLength(3).WithMessage("Nome deve possuir no mínimo 3 caracteres")
            .MaximumLength(50).WithMessage("Nome não pode ter mais de 50 caracteres")
            .When(c => !string.IsNullOrEmpty(c.Name));
        RuleFor(c => c.Document)
            .MaximumLength(25).WithMessage("Documento não pode ter mais de 25 caracteres")
            .Matches(@"^[\d.\-/]+$").WithMessage("Documento contém caracteres inválidos")
            .When(c => !string.IsNullOrEmpty(c.Document));
    }
}
