namespace Financeiro.Domain.Entities;

public abstract class EntityBase
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public Guid UsuarioId { get; protected set; }
    public DateTime CriadoEm { get; protected set; } = DateTime.UtcNow;

    protected EntityBase() { }

    protected EntityBase(Guid usuarioId)
    {
        UsuarioId = usuarioId;
    }
}
