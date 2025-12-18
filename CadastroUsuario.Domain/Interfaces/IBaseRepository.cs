namespace CadastroUsuario.Domain.Interfaces;

public interface IBaseRepository<TEntity>
{
    void Create(TEntity entity);
    void Update(TEntity entity);
    void Delete(TEntity entity);
    Task<TEntity> GetByIdAsync(Guid id);
    Task<List<TEntity>> GetAllAsync();
}