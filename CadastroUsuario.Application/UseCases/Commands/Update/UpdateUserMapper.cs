using CadastroUsuario.Application.DTOs;
using CadastroUsuario.Application.UseCases.Common.Mappings;
using CadastroUsuario.Domain.Entities;

namespace CadastroUsuario.Application.UseCases.Commands.Update;

public class UpdateUserMapper : BaseMapper<User, UpdateUserCommand, UserResponse>
{
    public UpdateUserMapper() : base()
    {
    }
}