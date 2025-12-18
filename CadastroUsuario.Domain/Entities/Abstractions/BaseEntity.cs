namespace CadastroUsuario.Domain.Entities.Abstractions;

public abstract class BaseEntity
{
    public Guid Id { get; init; }
    public DateTimeOffset? DateCreated { get; set; }
    public DateTimeOffset? DateUpdated { get; set; }
    public DateTimeOffset? DateDeleted { get; set; }
}