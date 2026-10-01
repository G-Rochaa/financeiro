using Financeiro.Domain.Entities;
using Financeiro.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Financeiro.Infrastructure.Persistence.Repositories;

public class DespesaRecorrenteRepository : IDespesaRecorrenteRepository
{
    private readonly FinanceiroDbContext _context;

    public DespesaRecorrenteRepository(FinanceiroDbContext context) => _context = context;

    public async Task<IReadOnlyList<DespesaRecorrente>> ListarPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default) =>
        await _context.DespesasRecorrentes.AsNoTracking()
            .Where(d => d.UsuarioId == usuarioId)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<DespesaRecorrente>> ListarAtivasAsync(Guid usuarioId, CancellationToken cancellationToken = default) =>
        await _context.DespesasRecorrentes.AsNoTracking()
            .Where(d => d.UsuarioId == usuarioId && d.Ativa)
            .ToListAsync(cancellationToken);

    public Task<DespesaRecorrente?> ObterPorIdAsync(Guid id, Guid usuarioId, CancellationToken cancellationToken = default) =>
        _context.DespesasRecorrentes.FirstOrDefaultAsync(d => d.Id == id && d.UsuarioId == usuarioId, cancellationToken);

    public async Task AdicionarAsync(DespesaRecorrente despesa, CancellationToken cancellationToken = default) =>
        await _context.DespesasRecorrentes.AddAsync(despesa, cancellationToken);
}
