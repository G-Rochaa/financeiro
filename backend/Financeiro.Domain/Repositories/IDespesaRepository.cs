using Financeiro.Domain.Entities;

namespace Financeiro.Domain.Repositories;

public interface IDespesaRepository
{
    Task<IReadOnlyList<Despesa>> ListarPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Despesa>> ListarAtivasFuturasAsync(Guid usuarioId, DateOnly dataReferencia, CancellationToken cancellationToken = default);
    Task<int> ContarAtrasadasAsync(Guid usuarioId, DateOnly dataReferencia, CancellationToken cancellationToken = default);
    Task<Despesa?> ObterPorIdAsync(Guid id, Guid usuarioId, CancellationToken cancellationToken = default);
    Task AdicionarAsync(Despesa despesa, CancellationToken cancellationToken = default);
    Task RemoverAsync(Despesa despesa, CancellationToken cancellationToken = default);
    Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default);
}
