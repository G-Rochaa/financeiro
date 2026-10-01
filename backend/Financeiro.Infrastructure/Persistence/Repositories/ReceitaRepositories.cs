using Financeiro.Domain.Entities;
using Financeiro.Domain.Enums;
using Financeiro.Domain.Repositories;
using Financeiro.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Financeiro.Infrastructure.Persistence.Repositories;

public class ReceitaRepository : IReceitaRepository
{
    private readonly FinanceiroDbContext _context;

    public ReceitaRepository(FinanceiroDbContext context) => _context = context;

    public async Task<IReadOnlyList<Receita>> ListarPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default) =>
        await _context.Receitas.Where(r => r.UsuarioId == usuarioId).OrderBy(r => r.DataPrevista).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Receita>> ListarAtivasFuturasAsync(Guid usuarioId, DateOnly dataReferencia, CancellationToken cancellationToken = default) =>
        await _context.Receitas
            .Where(r => r.UsuarioId == usuarioId && r.Status == StatusItem.Ativa && r.DataPrevista >= dataReferencia)
            .ToListAsync(cancellationToken);

    public Task<int> ContarAtrasadasAsync(Guid usuarioId, DateOnly dataReferencia, CancellationToken cancellationToken = default) =>
        _context.Receitas.CountAsync(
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

    public Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}

public class ReceitaRecorrenteRepository : IReceitaRecorrenteRepository
{
    private readonly FinanceiroDbContext _context;

    public ReceitaRecorrenteRepository(FinanceiroDbContext context) => _context = context;

    public async Task<IReadOnlyList<ReceitaRecorrente>> ListarPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default) =>
        await _context.ReceitasRecorrentes.Where(r => r.UsuarioId == usuarioId).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ReceitaRecorrente>> ListarAtivasAsync(Guid usuarioId, CancellationToken cancellationToken = default) =>
        await _context.ReceitasRecorrentes.Where(r => r.UsuarioId == usuarioId && r.Ativa).ToListAsync(cancellationToken);

    public Task<ReceitaRecorrente?> ObterPorIdAsync(Guid id, Guid usuarioId, CancellationToken cancellationToken = default) =>
        _context.ReceitasRecorrentes.FirstOrDefaultAsync(r => r.Id == id && r.UsuarioId == usuarioId, cancellationToken);

    public async Task AdicionarAsync(ReceitaRecorrente receita, CancellationToken cancellationToken = default) =>
        await _context.ReceitasRecorrentes.AddAsync(receita, cancellationToken);

    public Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}
