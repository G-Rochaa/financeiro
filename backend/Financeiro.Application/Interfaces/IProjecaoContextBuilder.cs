using Financeiro.Domain.ValueObjects;

namespace Financeiro.Application.Interfaces;

public interface IProjecaoContextBuilder
{
    Task<ContextoProjecao> ConstruirAsync(
        Guid usuarioId,
        DateOnly dataReferencia,
        MesReferencia mesInicial,
        int quantidadeMeses,
        IReadOnlyList<FluxoCaixa>? fluxosExtras = null,
        CancellationToken cancellationToken = default);
}
