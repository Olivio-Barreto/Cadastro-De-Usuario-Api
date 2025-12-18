using CadastroUsuario.Domain.Interfaces;
using CadastroUsuario.Infrastructure.Db;

namespace CadastroUsuario.Infrastructure.Persistence;

public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    public async Task CommitAsync(CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
    }
}