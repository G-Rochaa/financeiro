namespace Financeiro.Domain.Entities;

public class ReservaFinanceira
{
    public decimal ValorAtual { get; private set; }
    public decimal? Meta { get; private set; }

    private ReservaFinanceira() { }

    public static ReservaFinanceira Criar(decimal valorAtual, decimal? meta = null)
    {
        if (valorAtual < 0)
            throw new ArgumentException("Valor da reserva não pode ser negativo.", nameof(valorAtual));

        if (meta is < 0)
            throw new ArgumentException("Meta da reserva não pode ser negativa.", nameof(meta));

        return new ReservaFinanceira
        {
            ValorAtual = valorAtual,
            Meta = meta
        };
    }

    public void AtualizarValor(decimal valorAtual)
    {
        if (valorAtual < 0)
            throw new ArgumentException("Valor da reserva não pode ser negativo.", nameof(valorAtual));

        ValorAtual = valorAtual;
    }

    public void AtualizarMeta(decimal? meta)
    {
        if (meta is < 0)
            throw new ArgumentException("Meta da reserva não pode ser negativa.", nameof(meta));

        Meta = meta;
    }

    public decimal? ProgressoMetaPercentual =>
        Meta is > 0 ? Math.Round(ValorAtual / Meta.Value * 100, 2) : null;
}
