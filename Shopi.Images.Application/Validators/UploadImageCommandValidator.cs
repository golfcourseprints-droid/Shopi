using FluentValidation;
using Shopi.Images.Application.Commands;

namespace Shopi.Images.Application.Validators;

public class UploadImageCommandValidator : AbstractValidator<UploadImageCommand>
{
    public UploadImageCommandValidator()
    {
        RuleFor(u => u.ProductId).NotNull().WithMessage("Id do produto não pode estar vazio");
        RuleFor(u => u.FileName)
            .NotEmpty().WithMessage("Nome do arquivo não pode estar vazio")
            .MaximumLength(255).WithMessage("Nome do arquivo não pode ter mais de 255 caracteres")
            .Matches(@"^[a-zA-Z0-9_\-. ]+$").WithMessage("Nome do arquivo contém caracteres inválidos");
    }
}
