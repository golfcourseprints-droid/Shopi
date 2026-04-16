using FluentValidation;
using Shopi.Identity.Domain.Entities;

namespace Shopi.Identity.Application.Validators;

public class RegisterUserValidator : AbstractValidator<RegisterUser>
{
    public RegisterUserValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email não pode estar vazio")
            .EmailAddress().WithMessage("Email inválido")
            .MaximumLength(256).WithMessage("Email não pode ter mais de 256 caracteres");
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Senha não pode estar vazia")
            .MinimumLength(8).WithMessage("Senha deve possuir no mínimo 8 caracteres")
            .MaximumLength(128).WithMessage("Senha não pode ter mais de 128 caracteres")
            .Matches("[A-Z]").WithMessage("Senha deve possuir ao menos uma letra maiúscula")
            .Matches("[a-z]").WithMessage("Senha deve possuir ao menos uma letra minúscula")
            .Matches("[0-9]").WithMessage("Senha deve possuir ao menos um número");
    }
}