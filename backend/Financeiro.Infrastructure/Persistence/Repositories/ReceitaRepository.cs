using Financeiro.Domain.Entities;
using Financeiro.Domain.Enums;
using Financeiro.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Financeiro.Infrastructure.Persistence.Repositories;

public class ReceitaRepository : IReceitaRepository
{
    private readonly FinanceiroDbContext _context;

    public ReceitaRepository(FinanceiroDbContext context) => _context = context;

    public async Task<IReadOnlyList<Receita>> ListarPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default) =>
        await _context.Receitas.AsNoTracking()
            .Where(r => r.UsuarioId == usuarioId)
            .OrderBy(r => r.DataPrevista)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Receita>> ListarAtivasFuturasAsync(Guid usuarioId, DateOnly dataReferencia, CancellationToken cancellationToken = default) =>
        await _context.Receitas.AsNoTracking()
            .Where(r => r.UsuarioId == usuarioId && r.Status == StatusItem.Ativa && r.DataPrevista >= dataReferencia)
            .ToListAsync(cancellationToken);

    public Task<int> ContarAtrasadasAsync(Guid usuarioId, DateOnly dataReferencia, CancellationToken cancellationToken = default) =>
        _context.Receitas.AsNoTracking().CountAsync(
            r => r.UsuarioId == usuarioId && r.Status == StatusItem.Ativa && r.DataPrevista < dataReferencia,
            cancellationToken);

    public Task<Receita?> ObterPorIdAsync(Guid id, Guid usuarioId, CancellationToken cancellationToken = default) =>
        _context.Receitas.FirstOrDefaultAsync(r => r.Id == id && r.UsuarioId == usuarioId, cancellationToken);

    public async Task AdicionarAsync(Receita receita, CancellationToken cancellationToken = default) =>
        await _context.Receitas.AddAsync(receita, cancellationToken);

    public Task RemoverAsync(Receita receita, CancellationToken cancellationToken = default)
    {
        _context.Receitas.Remove(receita);
        return Task.CompletedTask;
    }
}
