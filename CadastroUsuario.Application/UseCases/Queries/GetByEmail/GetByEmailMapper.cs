using CadastroUsuario.Application.DTOs;
using CadastroUsuario.Application.UseCases.Common.Mappings;
using CadastroUsuario.Domain.Entities;

namespace CadastroUsuario.Application.UseCases.Queries.GetByEmail;

public class GetByEmailMapper : BaseMapper<User, GetByEmailQuery, UserResponse>
{
    public GetByEmailMapper() : base()
    {
    }
}