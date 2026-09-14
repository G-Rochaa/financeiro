using Financeiro.Domain.Entities;

namespace Financeiro.Domain.Repositories;

public interface IReceitaRecorrenteRepository
{
    Task<IReadOnlyList<ReceitaRecorrente>> ListarPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ReceitaRecorrente>> ListarAtivasAsync(Guid usuarioId, CancellationToken cancellationToken = default);
    Task<ReceitaRecorrente?> ObterPorIdAsync(Guid id, Guid usuarioId, CancellationToken cancellationToken = default);
    Task AdicionarAsync(ReceitaRecorrente receita, CancellationToken cancellationToken = default);
    Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default);
}
