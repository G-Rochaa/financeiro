using Financeiro.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Financeiro.Infrastructure.Persistence;

public class FinanceiroDbContext : DbContext
{
    public FinanceiroDbContext(DbContextOptions<FinanceiroDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<PerfilFinanceiro> PerfisFinanceiros => Set<PerfilFinanceiro>();
    public DbSet<Receita> Receitas => Set<Receita>();
    public DbSet<ReceitaRecorrente> ReceitasRecorrentes => Set<ReceitaRecorrente>();
    public DbSet<Despesa> Despesas => Set<Despesa>();
    public DbSet<DespesaRecorrente> DespesasRecorrentes => Set<DespesaRecorrente>();
    public DbSet<Parcelamento> Parcelamentos => Set<Parcelamento>();
    public DbSet<Parcela> Parcelas => Set<Parcela>();
    public DbSet<MovimentacaoReserva> MovimentacoesReserva => Set<MovimentacaoReserva>();
    public DbSet<AporteRecorrente> AportesRecorrentes => Set<AporteRecorrente>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FinanceiroDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
