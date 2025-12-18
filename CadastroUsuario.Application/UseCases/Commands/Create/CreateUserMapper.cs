using CadastroUsuario.Application.DTOs;
using CadastroUsuario.Application.UseCases.Common.Mappings;
using CadastroUsuario.Domain.Entities;

namespace CadastroUsuario.Application.UseCases.Commands.Create;

public sealed class CreateUserMapper : BaseMapper<User, CreateUserCommand, UserResponse>
{
    public CreateUserMapper() : base()
    {
    }
}