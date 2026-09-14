using Financeiro.Domain.Entities;

namespace Financeiro.Domain.Repositories;

public interface IParcelamentoRepository
{
    Task<IReadOnlyList<Parcelamento>> ListarPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Parcela>> ListarParcelasAtivasFuturasAsync(Guid usuarioId, DateOnly dataReferencia, CancellationToken cancellationToken = default);
    Task<Parcelamento?> ObterPorIdAsync(Guid id, Guid usuarioId, CancellationToken cancellationToken = default);
    Task AdicionarAsync(Parcelamento parcelamento, CancellationToken cancellationToken = default);
    Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default);
}
