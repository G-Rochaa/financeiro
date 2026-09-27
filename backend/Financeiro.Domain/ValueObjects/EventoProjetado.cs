using Financeiro.Domain.Enums;

namespace Financeiro.Domain.ValueObjects;

/// <summary>
/// Evento financeiro já aplicado na projeção, com o saldo resultante.
/// </summary>
public sealed record EventoProjetado(
    DateOnly DataOcorrencia,
    string Descricao,
    TipoFluxoCaixa Tipo,
    decimal Valor,
    string Origem,
    bool Simulado,
    decimal SaldoApos);
