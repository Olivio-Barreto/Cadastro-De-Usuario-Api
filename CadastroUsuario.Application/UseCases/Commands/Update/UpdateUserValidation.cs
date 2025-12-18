using FluentValidation;

namespace CadastroUsuario.Application.UseCases.Commands.Update
{
    public class UpdateUserValidation : AbstractValidator<UpdateUserCommand>
    {
        public UpdateUserValidation()
        {
            RuleFor(command => command.Id)
                .NotNull()
                .NotEqual(Guid.Empty);

            RuleFor(command => command.Name)
                .NotEmpty()
                .MinimumLength(3)
                .Unless(command => command.Name is null);

            RuleFor(command => command.Email)
                .EmailAddress()
                .Unless(command => command.Email is null);
        
            RuleFor(command => command.Password)
                .NotEmpty()
                .MinimumLength(6)
                .Unless(command => command.Password is null);
        
            RuleFor(command => command.Role)
                .NotEmpty()
                .IsInEnum()
                .Unless(command => command.Role is null);
        }
    }
}