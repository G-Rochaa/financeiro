using Financeiro.Domain.Entities;

namespace Financeiro.Domain.Repositories;

public interface IPerfilFinanceiroRepository
{
    Task<PerfilFinanceiro?> ObterPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default);
    Task AdicionarAsync(PerfilFinanceiro perfil, CancellationToken cancellationToken = default);
    Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default);
}
