namespace Financeiro.Domain;

/// <summary>
/// Relógio do domínio — evita DateTime.UtcNow espalhado e permite testes determinísticos.
/// </summary>
public interface IRelogio
{
    DateTimeOffset UtcAgora { get; }

    /// <summary>"Hoje" civil no fuso America/Sao_Paulo.</summary>
    DateOnly Hoje();
}
