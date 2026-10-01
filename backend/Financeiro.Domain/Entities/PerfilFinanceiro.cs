namespace Financeiro.Domain.Entities;

public class PerfilFinanceiro : EntityBase
{
    public decimal SaldoDisponivel { get; private set; }

    /// <summary>Piso da conta — não é o balde da reserva.</summary>
    public decimal SaldoMinimoDesejado { get; private set; }

    public DateTime DataAtualizacaoSaldo { get; private set; }

    /// <summary>Token de concorrência otimista (evita perda de atualização em aportes/retiradas simultâneos).</summary>
    public byte[] VersaoLinha { get; private set; } = [];

    public ReservaFinanceira Reserva { get; private set; } = null!;

    private PerfilFinanceiro() { }

    public static PerfilFinanceiro Criar(Guid usuarioId, decimal saldoDisponivel, decimal saldoMinimoDesejado = 0, decimal reservaValorAtual = 0, decimal? reservaMeta = null)
    {
        if (saldoDisponivel < 0)
            throw new DominioException("Saldo disponível não pode ser negativo.");

        if (saldoMinimoDesejado < 0)
            throw new DominioException("Saldo mínimo desejado não pode ser negativo.");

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
            throw new DominioException("Saldo disponível não pode ser negativo.");

        SaldoDisponivel = saldoDisponivel;
        DataAtualizacaoSaldo = DateTime.UtcNow;
    }

    public void AtualizarSaldoMinimoDesejado(decimal saldoMinimoDesejado)
    {
        if (saldoMinimoDesejado < 0)
            throw new DominioException("Saldo mínimo desejado não pode ser negativo.");

        SaldoMinimoDesejado = saldoMinimoDesejado;
    }

    public void AtualizarMetaReserva(decimal? meta)
    {
        Reserva.AtualizarMeta(meta);
    }

    public void Aportar(decimal valor)
    {
        if (valor <= 0)
            throw new DominioException("Valor do aporte deve ser maior que zero.");

        if (SaldoDisponivel < valor)
            throw new DominioException(
                $"Saldo disponível insuficiente para aporte. Disponível: {Moeda(SaldoDisponivel)}, solicitado: {Moeda(valor)}.",
                CodigosErro.SaldoInsuficiente);

        SaldoDisponivel -= valor;
        Reserva.AtualizarValor(Reserva.ValorAtual + valor);
        DataAtualizacaoSaldo = DateTime.UtcNow;
    }

    public void Retirar(decimal valor)
    {
        if (valor <= 0)
            throw new DominioException("Valor da retirada deve ser maior que zero.");

        if (Reserva.ValorAtual < valor)
            throw new DominioException(
                $"Reserva insuficiente para retirada. Disponível: {Moeda(Reserva.ValorAtual)}, solicitado: {Moeda(valor)}.",
                CodigosErro.ReservaInsuficiente);

        Reserva.AtualizarValor(Reserva.ValorAtual - valor);
        SaldoDisponivel += valor;
        DataAtualizacaoSaldo = DateTime.UtcNow;
    }

    private static string Moeda(decimal valor) => valor.ToString("C", CulturaBrasileira);

    private static readonly System.Globalization.CultureInfo CulturaBrasileira = new("pt-BR");
}
