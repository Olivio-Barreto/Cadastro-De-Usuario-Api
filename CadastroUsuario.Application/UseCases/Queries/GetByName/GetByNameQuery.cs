using CadastroUsuario.Application.DTOs;
using MediatR;

namespace CadastroUsuario.Application.UseCases.Queries.GetByName;


public record GetByNameQuery : IRequest<List<UserResponse>>
{
    public string Name { get; set; } = null!;
}