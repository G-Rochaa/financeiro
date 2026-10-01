namespace Financeiro.Domain.Entities;

public abstract class EntityBase
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public Guid UsuarioId { get; protected set; }

    /// <summary>Preenchido na persistência via <c>IRelogio</c> (interceptor).</summary>
    public DateTime CriadoEm { get; protected set; }

    protected EntityBase() { }

    protected EntityBase(Guid usuarioId)
    {
        UsuarioId = usuarioId;
    }
}
