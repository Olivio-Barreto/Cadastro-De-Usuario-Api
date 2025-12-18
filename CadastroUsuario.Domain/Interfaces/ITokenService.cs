using CadastroUsuario.Domain.Entities;

namespace CadastroUsuario.Domain.Interfaces;

public interface ITokenService
{
    string GenerateToken(User user);
}