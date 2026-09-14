using Financeiro.Domain.Entities;

namespace Financeiro.Domain.Repositories;

public interface IDespesaRecorrenteRepository
{
    Task<IReadOnlyList<DespesaRecorrente>> ListarPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DespesaRecorrente>> ListarAtivasAsync(Guid usuarioId, CancellationToken cancellationToken = default);
    Task<DespesaRecorrente?> ObterPorIdAsync(Guid id, Guid usuarioId, CancellationToken cancellationToken = default);
    Task AdicionarAsync(DespesaRecorrente despesa, CancellationToken cancellationToken = default);
    Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default);
}
