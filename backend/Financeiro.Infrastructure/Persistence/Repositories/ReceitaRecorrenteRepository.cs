using Financeiro.Domain.Entities;
using Financeiro.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Financeiro.Infrastructure.Persistence.Repositories;

public class ReceitaRecorrenteRepository : IReceitaRecorrenteRepository
{
    private readonly FinanceiroDbContext _context;

    public ReceitaRecorrenteRepository(FinanceiroDbContext context) => _context = context;

    public async Task<IReadOnlyList<ReceitaRecorrente>> ListarPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default) =>
        await _context.ReceitasRecorrentes.AsNoTracking()
            .Where(r => r.UsuarioId == usuarioId)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ReceitaRecorrente>> ListarAtivasAsync(Guid usuarioId, CancellationToken cancellationToken = default) =>
        await _context.ReceitasRecorrentes.AsNoTracking()
            .Where(r => r.UsuarioId == usuarioId && r.Ativa)
            .ToListAsync(cancellationToken);

    public Task<ReceitaRecorrente?> ObterPorIdAsync(Guid id, Guid usuarioId, CancellationToken cancellationToken = default) =>
        _context.ReceitasRecorrentes.FirstOrDefaultAsync(r => r.Id == id && r.UsuarioId == usuarioId, cancellationToken);

    public async Task AdicionarAsync(ReceitaRecorrente receita, CancellationToken cancellationToken = default) =>
        await _context.ReceitasRecorrentes.AddAsync(receita, cancellationToken);
}
