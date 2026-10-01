using Financeiro.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Financeiro.Infrastructure.Persistence.Configurations;

public class ParcelamentoConfiguration : IEntityTypeConfiguration<Parcelamento>
{
    public void Configure(EntityTypeBuilder<Parcelamento> builder)
    {
        builder.ToTable("Parcelamentos");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Descricao).HasMaxLength(200).IsRequired();
        builder.Property(p => p.ValorTotal).HasPrecision(18, 2);
        builder.HasMany(p => p.Parcelas)
            .WithOne()
            .HasForeignKey(p => p.ParcelamentoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
