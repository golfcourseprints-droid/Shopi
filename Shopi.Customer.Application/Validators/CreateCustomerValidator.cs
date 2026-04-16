using FluentValidation;
using Shopi.Customer.Application.Commands;

namespace Shopi.Customer.API.Validators;

public class CreateCustomerValidator : AbstractValidator<CreateCustomerCommand>
{
    public CreateCustomerValidator()
    {
        RuleFor(c => c.Email)
            .NotEmpty().WithMessage("Email não pode estar vazio")
            .EmailAddress().WithMessage("Email inválido")
            .MaximumLength(100).WithMessage("Email não pode ter mais de 100 caracteres");
        RuleFor(c => c.Document)
            .NotEmpty().WithMessage("Documento não pode estar vazio")
            .MaximumLength(25).WithMessage("Documento não pode ter mais de 25 caracteres")
            .Matches(@"^[\d.\-/]+$").WithMessage("Documento contém caracteres inválidos");
        RuleFor(c => c.Name)
            .NotEmpty().WithMessage("Nome não pode estar vazio")
            .MinimumLength(3).WithMessage("Nome precisa de no mínimo 3 caracteres")
            .MaximumLength(50).WithMessage("Nome não pode ter mais de 50 caracteres");
    }
}
