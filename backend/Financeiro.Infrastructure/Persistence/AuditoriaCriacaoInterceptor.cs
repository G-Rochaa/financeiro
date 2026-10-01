using Financeiro.Domain;
using Financeiro.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Financeiro.Infrastructure.Persistence;

/// <summary>
/// Define <c>CriadoEm</c> com o relógio da aplicação (sem DateTime.UtcNow no domínio).
/// </summary>
public sealed class AuditoriaCriacaoInterceptor : SaveChangesInterceptor
{
    private readonly IRelogio _relogio;

    public AuditoriaCriacaoInterceptor(IRelogio relogio) => _relogio = relogio;

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        Aplicar(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        Aplicar(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void Aplicar(DbContext? context)
    {
        if (context is null)
            return;

        var agora = _relogio.UtcAgora.UtcDateTime;

        foreach (var entrada in context.ChangeTracker.Entries())
        {
            if (entrada.State != EntityState.Added)
                continue;

            if (entrada.Entity is EntidadeBase && entrada.Property(nameof(EntidadeBase.CriadoEm)).CurrentValue is DateTime criadoEm
                && criadoEm == default)
            {
                entrada.Property(nameof(EntidadeBase.CriadoEm)).CurrentValue = agora;
            }
            else if (entrada.Entity is Usuario && entrada.Property(nameof(Usuario.CriadoEm)).CurrentValue is DateTime criadoUsuario
                && criadoUsuario == default)
            {
                entrada.Property(nameof(Usuario.CriadoEm)).CurrentValue = agora;
            }
        }
    }
}
