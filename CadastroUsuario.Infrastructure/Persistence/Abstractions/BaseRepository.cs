using CadastroUsuario.Domain.Entities.Abstractions;
using CadastroUsuario.Domain.Interfaces;
using CadastroUsuario.Infrastructure.Db;
using Microsoft.EntityFrameworkCore;

namespace CadastroUsuario.Infrastructure.Persistence.Abstractions;

public abstract class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity: BaseEntity
{
    protected readonly AppDbContext Context;

    protected BaseRepository(AppDbContext context)
    {
        Context = context;
    }
    
    public void Create(TEntity entity)
    {
        entity.DateCreated = DateTime.UtcNow.Date;
        Context.Set<TEntity>().Add(entity);
    }

    public void Update(TEntity entity)
    {
        entity.DateUpdated = DateTime.UtcNow.Date;
        Context.Set<TEntity>().Update(entity);
    }

    public void Delete(TEntity entity)
    {
        entity.DateDeleted = DateTime.UtcNow.Date;
        Context.Set<TEntity>().Remove(entity);
    }

    public async Task<TEntity> GetByIdAsync(Guid id)
    {
        return await Context.Set<TEntity>()
            .FirstOrDefaultAsync(e => e.Id.Equals(id)) ?? throw new KeyNotFoundException("Entity not found");
    }

    public async Task<List<TEntity>> GetAllAsync()
    {
        return await Context.Set<TEntity>().ToListAsync();
    }
}