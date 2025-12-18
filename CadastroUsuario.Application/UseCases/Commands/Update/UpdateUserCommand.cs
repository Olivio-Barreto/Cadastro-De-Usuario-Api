using CadastroUsuario.Application.DTOs;
using CadastroUsuario.Domain.Entities.enums;
using MediatR;

namespace CadastroUsuario.Application.UseCases.Commands.Update;

public record UpdateUserCommand : IRequest<UserResponse>
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; } 
    public string? Password { get; set; }
    public RoleTypes? Role { get; set; }
}