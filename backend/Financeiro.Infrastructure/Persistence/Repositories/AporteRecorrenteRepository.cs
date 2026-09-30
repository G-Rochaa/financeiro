using Financeiro.Domain.Entities;
using Financeiro.Domain.Repositories;
using Financeiro.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Financeiro.Infrastructure.Persistence.Repositories;

public class AporteRecorrenteRepository : IAporteRecorrenteRepository
{
    private readonly FinanceiroDbContext _context;

    public AporteRecorrenteRepository(FinanceiroDbContext context) => _context = context;

    public Task<AporteRecorrente?> ObterPorIdAsync(Guid id, Guid usuarioId, CancellationToken cancellationToken = default) =>
        _context.AportesRecorrentes.FirstOrDefaultAsync(a => a.Id == id && a.UsuarioId == usuarioId, cancellationToken);

    public Task<IReadOnlyList<AporteRecorrente>> ListarPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default) =>
        _context.AportesRecorrentes.Where(a => a.UsuarioId == usuarioId).ToListAsync(cancellationToken)
            .ContinueWith(t => (IReadOnlyList<AporteRecorrente>)t.Result, cancellationToken);

    public Task<IReadOnlyList<AporteRecorrente>> ListarAtivosPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default) =>
        _context.AportesRecorrentes.Where(a => a.UsuarioId == usuarioId && a.Ativa).ToListAsync(cancellationToken)
            .ContinueWith(t => (IReadOnlyList<AporteRecorrente>)t.Result, cancellationToken);

    public async Task AdicionarAsync(AporteRecorrente aporteRecorrente, CancellationToken cancellationToken = default) =>
        await _context.AportesRecorrentes.AddAsync(aporteRecorrente, cancellationToken);

    public Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}
