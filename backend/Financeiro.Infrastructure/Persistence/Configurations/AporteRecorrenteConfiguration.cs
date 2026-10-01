using Financeiro.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Financeiro.Infrastructure.Persistence.Configurations;

public class AporteRecorrenteConfiguration : IEntityTypeConfiguration<AporteRecorrente>
{
    public void Configure(EntityTypeBuilder<AporteRecorrente> builder)
    {
        builder.ToTable("AportesRecorrentes");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Descricao).HasMaxLength(200).IsRequired();
        builder.Property(a => a.Valor).HasPrecision(18, 2);
        builder.Property(a => a.Frequencia).HasConversion<string>().HasMaxLength(20);
        builder.HasIndex(a => a.UsuarioId);
    }
}
