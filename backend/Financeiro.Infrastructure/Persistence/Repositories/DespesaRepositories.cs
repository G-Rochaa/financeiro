using Financeiro.Domain.Entities;
using Financeiro.Domain.Enums;
using Financeiro.Domain.Repositories;
using Financeiro.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Financeiro.Infrastructure.Persistence.Repositories;

public class DespesaRepository : IDespesaRepository
{
    private readonly FinanceiroDbContext _context;

    public DespesaRepository(FinanceiroDbContext context) => _context = context;

    public Task<IReadOnlyList<Despesa>> ListarPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default) =>
        _context.Despesas.Where(d => d.UsuarioId == usuarioId).OrderBy(d => d.DataPrevista).ToListAsync(cancellationToken)
            .ContinueWith(t => (IReadOnlyList<Despesa>)t.Result, cancellationToken);

    public Task<IReadOnlyList<Despesa>> ListarAtivasFuturasAsync(Guid usuarioId, DateOnly dataReferencia, CancellationToken cancellationToken = default) =>
        _context.Despesas
            .Where(d => d.UsuarioId == usuarioId && d.Status == StatusItem.Ativa && d.DataPrevista >= dataReferencia)
            .ToListAsync(cancellationToken)
            .ContinueWith(t => (IReadOnlyList<Despesa>)t.Result, cancellationToken);

    public Task<int> ContarAtrasadasAsync(Guid usuarioId, DateOnly dataReferencia, CancellationToken cancellationToken = default) =>
        _context.Despesas.CountAsync(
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

    public Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}

public class DespesaRecorrenteRepository : IDespesaRecorrenteRepository
{
    private readonly FinanceiroDbContext _context;

    public DespesaRecorrenteRepository(FinanceiroDbContext context) => _context = context;

    public Task<IReadOnlyList<DespesaRecorrente>> ListarPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default) =>
        _context.DespesasRecorrentes.Where(d => d.UsuarioId == usuarioId).ToListAsync(cancellationToken)
            .ContinueWith(t => (IReadOnlyList<DespesaRecorrente>)t.Result, cancellationToken);

    public Task<IReadOnlyList<DespesaRecorrente>> ListarAtivasAsync(Guid usuarioId, CancellationToken cancellationToken = default) =>
        _context.DespesasRecorrentes.Where(d => d.UsuarioId == usuarioId && d.Ativa).ToListAsync(cancellationToken)
            .ContinueWith(t => (IReadOnlyList<DespesaRecorrente>)t.Result, cancellationToken);

    public Task<DespesaRecorrente?> ObterPorIdAsync(Guid id, Guid usuarioId, CancellationToken cancellationToken = default) =>
        _context.DespesasRecorrentes.FirstOrDefaultAsync(d => d.Id == id && d.UsuarioId == usuarioId, cancellationToken);

    public async Task AdicionarAsync(DespesaRecorrente despesa, CancellationToken cancellationToken = default) =>
        await _context.DespesasRecorrentes.AddAsync(despesa, cancellationToken);

    public Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}

public class ParcelamentoRepository : IParcelamentoRepository
{
    private readonly FinanceiroDbContext _context;

    public ParcelamentoRepository(FinanceiroDbContext context) => _context = context;

    public async Task<IReadOnlyList<Parcelamento>> ListarPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default)
    {
        return await _context.Parcelamentos
            .Include(p => p.Parcelas)
            .Where(p => p.UsuarioId == usuarioId)
            .OrderByDescending(p => p.DataCompra)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Parcela>> ListarParcelasAtivasFuturasAsync(Guid usuarioId, DateOnly dataReferencia, CancellationToken cancellationToken = default)
    {
        return await _context.Parcelas
            .Where(p => p.Status == StatusItem.Ativa && p.DataVencimento >= dataReferencia)
            .Join(
                _context.Parcelamentos.Where(p => p.UsuarioId == usuarioId),
                parcela => parcela.ParcelamentoId,
                parcelamento => parcelamento.Id,
                (parcela, _) => parcela)
            .ToListAsync(cancellationToken);
    }

    public Task<Parcelamento?> ObterPorIdAsync(Guid id, Guid usuarioId, CancellationToken cancellationToken = default) =>
        _context.Parcelamentos
            .Include(p => p.Parcelas)
            .FirstOrDefaultAsync(p => p.Id == id && p.UsuarioId == usuarioId, cancellationToken);

    public async Task AdicionarAsync(Parcelamento parcelamento, CancellationToken cancellationToken = default) =>
        await _context.Parcelamentos.AddAsync(parcelamento, cancellationToken);

    public Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}

public class MovimentacaoReservaRepository : IMovimentacaoReservaRepository
{
    private readonly FinanceiroDbContext _context;

    public MovimentacaoReservaRepository(FinanceiroDbContext context) => _context = context;

    public Task<IReadOnlyList<MovimentacaoReserva>> ListarPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default) =>
        _context.MovimentacoesReserva
            .Where(m => m.UsuarioId == usuarioId)
            .OrderByDescending(m => m.Data)
            .ToListAsync(cancellationToken)
            .ContinueWith(t => (IReadOnlyList<MovimentacaoReserva>)t.Result, cancellationToken);

    public async Task AdicionarAsync(MovimentacaoReserva movimentacao, CancellationToken cancellationToken = default) =>
        await _context.MovimentacoesReserva.AddAsync(movimentacao, cancellationToken);

    public Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}
