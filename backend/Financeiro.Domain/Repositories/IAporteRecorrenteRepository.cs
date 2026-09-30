using Financeiro.Domain.Entities;

namespace Financeiro.Domain.Repositories;

public interface IAporteRecorrenteRepository
{
    Task<AporteRecorrente?> ObterPorIdAsync(Guid id, Guid usuarioId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AporteRecorrente>> ListarPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AporteRecorrente>> ListarAtivosPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default);
    Task AdicionarAsync(AporteRecorrente aporteRecorrente, CancellationToken cancellationToken = default);
    Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default);
}
