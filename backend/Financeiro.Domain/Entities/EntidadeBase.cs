namespace Financeiro.Domain.Entities;

public abstract class EntidadeBase
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public Guid UsuarioId { get; protected set; }

    /// <summary>Preenchido na persistência via <c>IRelogio</c> (interceptor).</summary>
    public DateTime CriadoEm { get; protected set; }

    protected EntidadeBase() { }

    protected EntidadeBase(Guid usuarioId)
    {
        UsuarioId = usuarioId;
    }
}
