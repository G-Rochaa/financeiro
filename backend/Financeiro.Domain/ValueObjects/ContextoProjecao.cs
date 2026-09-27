namespace Financeiro.Domain.ValueObjects;

/// <param name="SaldoMinimoDesejado">Piso da conta (não a reserva).</param>
/// <param name="ReservaAtual">Balde separado; o motor não o debita automaticamente.</param>
public sealed record ContextoProjecao(
    decimal SaldoDisponivelInicial,
    decimal ReservaAtual,
    decimal SaldoMinimoDesejado,
    MesReferencia MesInicial,
    int QuantidadeMeses,
    IReadOnlyList<FluxoCaixa> Fluxos);
