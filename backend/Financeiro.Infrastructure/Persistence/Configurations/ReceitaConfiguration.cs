using Financeiro.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Financeiro.Infrastructure.Persistence.Configurations;

public class ReceitaConfiguration : IEntityTypeConfiguration<Receita>
{
    public void Configure(EntityTypeBuilder<Receita> builder)
    {
        builder.ToTable("Receitas");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Descricao).HasMaxLength(200).IsRequired();
        builder.Property(r => r.Categoria).HasMaxLength(100);
        builder.Property(r => r.Valor).HasPrecision(18, 2);
        builder.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);
    }
}
