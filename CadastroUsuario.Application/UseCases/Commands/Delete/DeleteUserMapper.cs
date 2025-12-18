using CadastroUsuario.Application.DTOs;
using CadastroUsuario.Application.UseCases.Common.Mappings;
using CadastroUsuario.Domain.Entities;

namespace CadastroUsuario.Application.UseCases.Commands.Delete;

public sealed class DeleteUserMapper : BaseMapper<User, DeleteUserCommand, UserResponse>
{
    public DeleteUserMapper() : base()
    {
    }
}