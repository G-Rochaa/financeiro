using Financeiro.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Financeiro.Infrastructure.Persistence.Configurations;

public class DespesaConfiguration : IEntityTypeConfiguration<Despesa>
{
    public void Configure(EntityTypeBuilder<Despesa> builder)
    {
        builder.ToTable("Despesas");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Descricao).HasMaxLength(200).IsRequired();
        builder.Property(d => d.Categoria).HasMaxLength(100);
        builder.Property(d => d.Valor).HasPrecision(18, 2);
        builder.Property(d => d.Status).HasConversion<string>().HasMaxLength(20);
    }
}
