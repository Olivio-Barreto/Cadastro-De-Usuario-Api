using FluentValidation;

namespace CadastroUsuario.Application.UseCases.Commands.Delete
{
    public class DeleteUserValidation : AbstractValidator<DeleteUserCommand>
    {
        public DeleteUserValidation()
        {
            RuleFor(command => command.Id)
                .NotNull()
                .NotEqual(Guid.Empty);
        }
    }
}