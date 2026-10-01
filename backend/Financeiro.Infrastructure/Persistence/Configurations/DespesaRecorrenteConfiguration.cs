using Financeiro.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Financeiro.Infrastructure.Persistence.Configurations;

public class DespesaRecorrenteConfiguration : IEntityTypeConfiguration<DespesaRecorrente>
{
    public void Configure(EntityTypeBuilder<DespesaRecorrente> builder)
    {
        builder.ToTable("DespesasRecorrentes");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Descricao).HasMaxLength(200).IsRequired();
        builder.Property(d => d.Categoria).HasMaxLength(100);
        builder.Property(d => d.Valor).HasPrecision(18, 2);
        builder.Property(d => d.Frequencia).HasConversion<string>().HasMaxLength(20);
    }
}
