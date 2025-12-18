using CadastroUsuario.Domain.Entities.enums;
using FluentValidation;

namespace CadastroUsuario.Application.UseCases.Commands.Create;

public sealed class CreateUserValidation : AbstractValidator<CreateUserCommand>
{
    public CreateUserValidation()
    {
        RuleFor(command => command.Name)
            .NotNull()
            .NotEmpty()
            .MinimumLength(3);
        
        RuleFor(command => command.Email)
            .NotNull()
            .NotEmpty()
            .EmailAddress();

        RuleFor(command => command.Password)
            .NotNull()
            .NotEmpty()
            .MinimumLength(6);

        RuleFor(command => command.Role)
            .NotNull()
            .NotEmpty()
            .IsEnumName(typeof(RoleTypes), false);
    }
}