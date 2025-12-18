using CadastroUsuario.Domain.Entities.enums;

namespace CadastroUsuario.Application.DTOs;

#nullable disable
public record UserResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Role { get; set; }
}