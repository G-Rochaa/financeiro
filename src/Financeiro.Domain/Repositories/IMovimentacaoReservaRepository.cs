using Financeiro.Domain.Entities;

namespace Financeiro.Domain.Repositories;

public interface IMovimentacaoReservaRepository
{
    Task<IReadOnlyList<MovimentacaoReserva>> ListarPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default);
    Task AdicionarAsync(MovimentacaoReserva movimentacao, CancellationToken cancellationToken = default);
    Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default);
}
