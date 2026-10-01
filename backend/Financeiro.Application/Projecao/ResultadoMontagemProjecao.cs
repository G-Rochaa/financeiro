using Financeiro.Domain.Entities;
using Financeiro.Domain.ValueObjects;

namespace Financeiro.Application.Projecao;

/// <summary>
/// Resultado da montagem do contexto: evita o dashboard repetir as mesmas consultas da projeção.
/// </summary>
public sealed class ResultadoMontagemProjecao
{
    public required ContextoProjecao Contexto { get; init; }
    public required PerfilFinanceiro Perfil { get; init; }
    public required IReadOnlyList<ReceitaRecorrente> ReceitasRecorrentes { get; init; }
    public required IReadOnlyList<DespesaRecorrente> DespesasRecorrentes { get; init; }
    public required IReadOnlyList<Parcelamento> Parcelamentos { get; init; }
}
