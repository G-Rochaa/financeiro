using Financeiro.Application.Projecao;
using Financeiro.Domain.ValueObjects;

namespace Financeiro.Application.Interfaces;

public interface IProjecaoContextBuilder
{
    Task<ResultadoMontagemProjecao> MontarAsync(
        Guid usuarioId,
        DateOnly dataReferencia,
        MesReferencia mesInicial,
        int quantidadeMeses,
        IReadOnlyList<FluxoCaixa>? fluxosExtras = null,
        CancellationToken cancellationToken = default);
}
