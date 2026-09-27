namespace Financeiro.Domain.ValueObjects;

/// <param name="SaldoMinimoDesejado">Piso da conta — distinto do balde <paramref name="ReservaAtual"/>.</param>
public sealed record ContextoProjecao(
    decimal SaldoDisponivelInicial,
    decimal ReservaAtual,
    decimal SaldoMinimoDesejado,
    MesReferencia MesInicial,
    int QuantidadeMeses,
    IReadOnlyList<FluxoCaixa> Fluxos);
