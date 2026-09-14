namespace Financeiro.Domain.ValueObjects;

public sealed record ContextoProjecao(
    decimal SaldoDisponivelInicial,
    decimal ReservaAtual,
    decimal SaldoMinimoDesejado,
    MesReferencia MesInicial,
    int QuantidadeMeses,
    IReadOnlyList<FluxoCaixa> Fluxos);
