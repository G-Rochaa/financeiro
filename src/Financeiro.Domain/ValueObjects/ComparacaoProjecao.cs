namespace Financeiro.Domain.ValueObjects;

public sealed record ComparacaoProjecao(
    ProjecaoFinanceira ProjecaoAtual,
    ProjecaoFinanceira ProjecaoComSimulacao,
    decimal ImpactoMenorSaldo,
    decimal ImpactoSaldoFinal,
    bool CompraAfetaSaldoMinimo,
    bool CompraPrecisariaUsarReserva);
