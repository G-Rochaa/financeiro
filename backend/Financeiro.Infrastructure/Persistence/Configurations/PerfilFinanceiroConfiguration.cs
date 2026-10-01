using Financeiro.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Financeiro.Infrastructure.Persistence.Configurations;

public class PerfilFinanceiroConfiguration : IEntityTypeConfiguration<PerfilFinanceiro>
{
    public void Configure(EntityTypeBuilder<PerfilFinanceiro> builder)
    {
        builder.ToTable("PerfisFinanceiros");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.SaldoDisponivel).HasPrecision(18, 2);
        builder.Property(p => p.SaldoMinimoDesejado).HasPrecision(18, 2);
        builder.Property(p => p.VersaoLinha).IsRowVersion();
        builder.OwnsOne(p => p.Reserva, reserva =>
        {
            reserva.Property(r => r.ValorAtual).HasColumnName("ReservaValorAtual").HasPrecision(18, 2);
            reserva.Property(r => r.Meta).HasColumnName("ReservaMeta").HasPrecision(18, 2);
        });
        builder.HasIndex(p => p.UsuarioId).IsUnique();
    }
}
