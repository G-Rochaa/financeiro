using Financeiro.Domain.Entities;

namespace Financeiro.Domain.Repositories;

public interface IReceitaRepository
{
    Task<IReadOnlyList<Receita>> ListarPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Receita>> ListarAtivasFuturasAsync(Guid usuarioId, DateOnly dataReferencia, CancellationToken cancellationToken = default);
    Task<int> ContarAtrasadasAsync(Guid usuarioId, DateOnly dataReferencia, CancellationToken cancellationToken = default);
    Task<Receita?> ObterPorIdAsync(Guid id, Guid usuarioId, CancellationToken cancellationToken = default);
    Task AdicionarAsync(Receita receita, CancellationToken cancellationToken = default);
    Task RemoverAsync(Receita receita, CancellationToken cancellationToken = default);
    Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default);
}
