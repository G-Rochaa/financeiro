namespace Financeiro.Domain.Entities;

public class PerfilFinanceiro : EntityBase
{
    public decimal SaldoDisponivel { get; private set; }

    /// <summary>
    /// Piso desejado do saldo da conta (não é o balde da reserva financeira).
    /// Usado na classificação da projeção; a reserva permanece separada.
    /// </summary>
    public decimal SaldoMinimoDesejado { get; private set; }

    public DateTime DataAtualizacaoSaldo { get; private set; }

    public ReservaFinanceira Reserva { get; private set; } = null!;

    private PerfilFinanceiro() { }

    public static PerfilFinanceiro Criar(Guid usuarioId, decimal saldoDisponivel, decimal saldoMinimoDesejado = 0, decimal reservaValorAtual = 0, decimal? reservaMeta = null)
    {
        if (saldoDisponivel < 0)
            throw new ArgumentException("Saldo disponível não pode ser negativo.", nameof(saldoDisponivel));

        if (saldoMinimoDesejado < 0)
            throw new ArgumentException("Saldo mínimo desejado não pode ser negativo.", nameof(saldoMinimoDesejado));

        return new PerfilFinanceiro
        {
            UsuarioId = usuarioId,
            SaldoDisponivel = saldoDisponivel,
            SaldoMinimoDesejado = saldoMinimoDesejado,
            DataAtualizacaoSaldo = DateTime.UtcNow,
            Reserva = ReservaFinanceira.Criar(reservaValorAtual, reservaMeta)
        };
    }

    public void AtualizarSaldo(decimal saldoDisponivel)
    {
        if (saldoDisponivel < 0)
            throw new ArgumentException("Saldo disponível não pode ser negativo.", nameof(saldoDisponivel));

        SaldoDisponivel = saldoDisponivel;
        DataAtualizacaoSaldo = DateTime.UtcNow;
    }

    public void AtualizarSaldoMinimoDesejado(decimal saldoMinimoDesejado)
    {
        if (saldoMinimoDesejado < 0)
            throw new ArgumentException("Saldo mínimo desejado não pode ser negativo.", nameof(saldoMinimoDesejado));

        SaldoMinimoDesejado = saldoMinimoDesejado;
    }

    public void AtualizarMetaReserva(decimal? meta)
    {
        Reserva.AtualizarMeta(meta);
    }
}
