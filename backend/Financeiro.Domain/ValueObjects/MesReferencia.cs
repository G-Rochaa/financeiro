namespace Financeiro.Domain.ValueObjects;

public readonly record struct MesReferencia(int Ano, int Mes)
{
    public static MesReferencia FromDate(DateOnly data) => new(data.Year, data.Month);

    /// <summary>Mês civil de <see cref="DataReferenciaProjecao.Hoje"/> (fuso America/Sao_Paulo).</summary>
    public static MesReferencia Atual() => FromDate(DataReferenciaProjecao.Hoje());

    public MesReferencia Proximo() => Mes == 12 ? new MesReferencia(Ano + 1, 1) : new(Ano, Mes + 1);

    public DateOnly PrimeiroDia() => new(Ano, Mes, 1);

    public override string ToString() => $"{Ano:D4}-{Mes:D2}";
}
