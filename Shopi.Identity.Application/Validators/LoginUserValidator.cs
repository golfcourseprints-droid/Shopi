using FluentValidation;
using Shopi.Identity.Domain.Entities;

namespace Shopi.Identity.Application.Validators;

public class LoginUserValidator : AbstractValidator<LoginUser>
{
    public LoginUserValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email não pode estar vazio")
            .EmailAddress().WithMessage("Email inválido")
            .MaximumLength(256).WithMessage("Email não pode ter mais de 256 caracteres");
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Senha não pode estar vazia")
            .MaximumLength(128).WithMessage("Senha não pode ter mais de 128 caracteres");
    }
}