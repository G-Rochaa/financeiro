using Financeiro.Domain.Entities;
using Financeiro.Domain.Enums;
using Financeiro.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Financeiro.Infrastructure.Persistence.Repositories;

public class DespesaRepository : IDespesaRepository
{
    private readonly FinanceiroDbContext _context;

    public DespesaRepository(FinanceiroDbContext context) => _context = context;

    public async Task<IReadOnlyList<Despesa>> ListarPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default) =>
        await _context.Despesas.AsNoTracking()
            .Where(d => d.UsuarioId == usuarioId)
            .OrderBy(d => d.DataPrevista)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Despesa>> ListarAtivasFuturasAsync(Guid usuarioId, DateOnly dataReferencia, CancellationToken cancellationToken = default) =>
        await _context.Despesas.AsNoTracking()
            .Where(d => d.UsuarioId == usuarioId && d.Status == StatusItem.Ativa && d.DataPrevista >= dataReferencia)
            .ToListAsync(cancellationToken);

    public Task<int> ContarAtrasadasAsync(Guid usuarioId, DateOnly dataReferencia, CancellationToken cancellationToken = default) =>
        _context.Despesas.AsNoTracking().CountAsync(
            d => d.UsuarioId == usuarioId && d.Status == StatusItem.Ativa && d.DataPrevista < dataReferencia,
            cancellationToken);

    public Task<Despesa?> ObterPorIdAsync(Guid id, Guid usuarioId, CancellationToken cancellationToken = default) =>
        _context.Despesas.FirstOrDefaultAsync(d => d.Id == id && d.UsuarioId == usuarioId, cancellationToken);

    public async Task AdicionarAsync(Despesa despesa, CancellationToken cancellationToken = default) =>
        await _context.Despesas.AddAsync(despesa, cancellationToken);

    public Task RemoverAsync(Despesa despesa, CancellationToken cancellationToken = default)
    {
        _context.Despesas.Remove(despesa);
        return Task.CompletedTask;
    }
}
