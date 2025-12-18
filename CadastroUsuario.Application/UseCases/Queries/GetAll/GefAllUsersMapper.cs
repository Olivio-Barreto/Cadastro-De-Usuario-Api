using CadastroUsuario.Application.DTOs;
using CadastroUsuario.Application.UseCases.Common.Mappings;
using CadastroUsuario.Domain.Entities;

namespace CadastroUsuario.Application.UseCases.Queries.GetAll;

public class GefAllUsersMapper : BaseMapper<User, GetAllUsersQuery, UserResponse>
{
    public GefAllUsersMapper() : base()
    {
    }
}