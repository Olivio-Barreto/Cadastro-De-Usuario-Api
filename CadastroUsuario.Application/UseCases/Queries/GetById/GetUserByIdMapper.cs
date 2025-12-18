using CadastroUsuario.Application.DTOs;
using CadastroUsuario.Application.UseCases.Common.Mappings;
using CadastroUsuario.Application.UseCases.Queries.GetById;
using CadastroUsuario.Domain.Entities;

namespace CadastroUsuario.Application.UseCases.Queries.GetByIdQuery;

public class GetUserByIdMapper : BaseMapper<User, GetUserByIdQuery, UserResponse>
{
    public GetUserByIdMapper() : base()
    {
    }
}