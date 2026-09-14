namespace Financeiro.Domain.ValueObjects;

public sealed record ProjecaoFinanceira(
    IReadOnlyList<MesProjecao> Meses,
    decimal SaldoInicial,
    decimal SaldoFinal,
    decimal MenorSaldo,
    MesReferencia MesMenorSaldo,
    decimal MaiorSobra,
    MesReferencia MesMaiorSobra,
    decimal ReservaAtual,
    decimal SaldoMinimoDesejado,
    IReadOnlyList<MesReferencia> MesesAbaixoSaldoMinimo,
    IReadOnlyList<MesReferencia> MesesPrecisariaUsarReserva);
