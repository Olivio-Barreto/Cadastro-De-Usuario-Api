using CadastroUsuario.Domain.Entities;

namespace CadastroUsuario.Domain.Interfaces;

public interface IUserRepository : IBaseRepository<User>
{
    Task<List<User>> GetByNameAsync(string userName);
    Task<User> GetByEmailAsync(string email);
    Task<bool> ExistsByEmailAsync(string email);
}