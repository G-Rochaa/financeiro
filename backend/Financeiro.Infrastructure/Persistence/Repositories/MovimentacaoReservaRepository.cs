using Financeiro.Domain.Entities;
using Financeiro.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Financeiro.Infrastructure.Persistence.Repositories;

public class MovimentacaoReservaRepository : IMovimentacaoReservaRepository
{
    private readonly FinanceiroDbContext _context;

    public MovimentacaoReservaRepository(FinanceiroDbContext context) => _context = context;

    public async Task<IReadOnlyList<MovimentacaoReserva>> ListarPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default) =>
        await _context.MovimentacoesReserva.AsNoTracking()
            .Where(m => m.UsuarioId == usuarioId)
            .OrderByDescending(m => m.Data)
            .ToListAsync(cancellationToken);

    public async Task AdicionarAsync(MovimentacaoReserva movimentacao, CancellationToken cancellationToken = default) =>
        await _context.MovimentacoesReserva.AddAsync(movimentacao, cancellationToken);
}
