using Financeiro.Domain.Entities;
using Financeiro.Domain.Enums;
using Financeiro.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Financeiro.Infrastructure.Persistence.Repositories;

public class ParcelamentoRepository : IParcelamentoRepository
{
    private readonly FinanceiroDbContext _context;

    public ParcelamentoRepository(FinanceiroDbContext context) => _context = context;

    public async Task<IReadOnlyList<Parcelamento>> ListarPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default) =>
        await _context.Parcelamentos.AsNoTracking()
            .Include(p => p.Parcelas)
            .Where(p => p.UsuarioId == usuarioId)
            .OrderByDescending(p => p.DataCompra)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Parcela>> ListarParcelasAtivasFuturasAsync(Guid usuarioId, DateOnly dataReferencia, CancellationToken cancellationToken = default) =>
        await _context.Parcelas.AsNoTracking()
            .Where(p => p.Status == StatusItem.Ativa && p.DataVencimento >= dataReferencia)
            .Join(
                _context.Parcelamentos.AsNoTracking().Where(p => p.UsuarioId == usuarioId),
                parcela => parcela.ParcelamentoId,
                parcelamento => parcelamento.Id,
                (parcela, _) => parcela)
            .ToListAsync(cancellationToken);

    public Task<Parcelamento?> ObterPorIdAsync(Guid id, Guid usuarioId, CancellationToken cancellationToken = default) =>
        _context.Parcelamentos
            .Include(p => p.Parcelas)
            .FirstOrDefaultAsync(p => p.Id == id && p.UsuarioId == usuarioId, cancellationToken);

    public async Task AdicionarAsync(Parcelamento parcelamento, CancellationToken cancellationToken = default) =>
        await _context.Parcelamentos.AddAsync(parcelamento, cancellationToken);
}
