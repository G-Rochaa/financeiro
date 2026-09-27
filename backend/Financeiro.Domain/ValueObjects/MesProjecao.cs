using Financeiro.Domain.Enums;

namespace Financeiro.Domain.ValueObjects;

public sealed record MesProjecao(
    MesReferencia Mes,
    decimal SaldoInicial,
    decimal TotalReceitas,
    decimal TotalDespesas,
    decimal SaldoFinal,
    decimal SobraDoMes,
    decimal MenorSaldo,
    ClassificacaoSaldo Classificacao,
    bool AbaixoSaldoMinimo,
    bool PrecisariaUsarReserva,
    IReadOnlyList<EventoProjetado> Eventos);
