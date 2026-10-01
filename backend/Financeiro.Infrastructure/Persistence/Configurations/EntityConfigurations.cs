using Financeiro.Domain.Entities;
using Financeiro.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Financeiro.Infrastructure.Persistence.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Nome).HasMaxLength(150).IsRequired();
        builder.Property(u => u.Email).HasMaxLength(200).IsRequired();
        builder.HasIndex(u => u.Email).IsUnique();
        builder.Property(u => u.PasswordHash).HasMaxLength(500).IsRequired();
    }
}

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

public class ReceitaRecorrenteConfiguration : IEntityTypeConfiguration<ReceitaRecorrente>
{
    public void Configure(EntityTypeBuilder<ReceitaRecorrente> builder)
    {
        builder.ToTable("ReceitasRecorrentes");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Descricao).HasMaxLength(200).IsRequired();
        builder.Property(r => r.Categoria).HasMaxLength(100);
        builder.Property(r => r.Valor).HasPrecision(18, 2);
        builder.Property(r => r.Frequencia).HasConversion<string>().HasMaxLength(20);
    }
}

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

public class ParcelaConfiguration : IEntityTypeConfiguration<Parcela>
{
    public void Configure(EntityTypeBuilder<Parcela> builder)
    {
        builder.ToTable("Parcelas");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Valor).HasPrecision(18, 2);
        builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);
    }
}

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
