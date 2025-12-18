using CadastroUsuario.Application.DTOs;
using CadastroUsuario.Application.UseCases.Common.Mappings;
using CadastroUsuario.Domain.Entities;

namespace CadastroUsuario.Application.UseCases.Queries.GetByName
{
    public class GetByNameMapper : BaseMapper<User, GetByNameQuery, UserResponse>
    {
        public GetByNameMapper() : base()
        {
        }
    }
}