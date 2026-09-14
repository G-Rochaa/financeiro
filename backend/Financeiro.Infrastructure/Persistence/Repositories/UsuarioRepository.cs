using Financeiro.Domain.Entities;
using Financeiro.Domain.Repositories;
using Financeiro.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Financeiro.Infrastructure.Persistence.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly FinanceiroDbContext _context;

    public UsuarioRepository(FinanceiroDbContext context) => _context = context;

    public Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken cancellationToken = default) =>
        _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

    public Task<Usuario?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public async Task AdicionarAsync(Usuario usuario, CancellationToken cancellationToken = default) =>
        await _context.Usuarios.AddAsync(usuario, cancellationToken);

    public Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}

public class PerfilFinanceiroRepository : IPerfilFinanceiroRepository
{
    private readonly FinanceiroDbContext _context;

    public PerfilFinanceiroRepository(FinanceiroDbContext context) => _context = context;

    public Task<PerfilFinanceiro?> ObterPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default) =>
        _context.PerfisFinanceiros.FirstOrDefaultAsync(p => p.UsuarioId == usuarioId, cancellationToken);

    public async Task AdicionarAsync(PerfilFinanceiro perfil, CancellationToken cancellationToken = default) =>
        await _context.PerfisFinanceiros.AddAsync(perfil, cancellationToken);

    public Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}
