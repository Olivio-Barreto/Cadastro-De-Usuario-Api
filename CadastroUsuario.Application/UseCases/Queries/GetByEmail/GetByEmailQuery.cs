using CadastroUsuario.Application.DTOs;
using MediatR;

namespace CadastroUsuario.Application.UseCases.Queries.GetByEmail
{
    public record GetByEmailQuery : IRequest<UserResponse>
    {
        public string Email { get; set; } = null!;
    }
}