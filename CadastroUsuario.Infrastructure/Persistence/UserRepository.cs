using CadastroUsuario.Domain.Entities;
using CadastroUsuario.Domain.Interfaces;
using CadastroUsuario.Infrastructure.Db;
using CadastroUsuario.Infrastructure.Persistence.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CadastroUsuario.Infrastructure.Persistence;

public class UserRepository : BaseRepository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<List<User>> GetByNameAsync(string userName)
    {
        return await Context.Users
            .Where(x => x.Name.Equals(userName, StringComparison.OrdinalIgnoreCase))
            .OrderBy(x => x.Name)
            .ToListAsync();
    }

    public async Task<User> GetByEmailAsync(string email)
    {
        var user = await Context.Users
            .FirstOrDefaultAsync(user => user.Email.ToLower() == email.ToLower());
        return user ?? throw new KeyNotFoundException();
    }

    public async Task<bool> ExistsByEmailAsync(string email)
    {
        var exists = await Context.Users
            .AnyAsync(user => user.Email.ToLower() == email.ToLower());
        return exists;
    }
}