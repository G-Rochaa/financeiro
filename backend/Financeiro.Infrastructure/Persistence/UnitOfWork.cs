using Financeiro.Domain.Repositories;

namespace Financeiro.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly FinanceiroDbContext _context;

    public UnitOfWork(FinanceiroDbContext context) => _context = context;

    public Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}
