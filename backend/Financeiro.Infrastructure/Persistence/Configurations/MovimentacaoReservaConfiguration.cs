using Financeiro.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Financeiro.Infrastructure.Persistence.Configurations;

public class MovimentacaoReservaConfiguration : IEntityTypeConfiguration<MovimentacaoReserva>
{
    public void Configure(EntityTypeBuilder<MovimentacaoReserva> builder)
    {
        builder.ToTable("MovimentacoesReserva");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Valor).HasPrecision(18, 2);
        builder.Property(m => m.Descricao).HasMaxLength(200);
        builder.Property(m => m.Tipo).HasConversion<string>().HasMaxLength(20);
    }
}
