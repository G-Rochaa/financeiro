using Financeiro.Domain.Entities;
using Financeiro.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Financeiro.Infrastructure.Persistence.Repositories;

public class PerfilFinanceiroRepository : IPerfilFinanceiroRepository
{
    private readonly FinanceiroDbContext _context;

    public PerfilFinanceiroRepository(FinanceiroDbContext context) => _context = context;

    public Task<PerfilFinanceiro?> ObterPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default) =>
        _context.PerfisFinanceiros.FirstOrDefaultAsync(p => p.UsuarioId == usuarioId, cancellationToken);

    public async Task AdicionarAsync(PerfilFinanceiro perfil, CancellationToken cancellationToken = default) =>
        await _context.PerfisFinanceiros.AddAsync(perfil, cancellationToken);
}
