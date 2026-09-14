using Financeiro.Domain.Enums;

namespace Financeiro.Domain.Entities;

public class Parcelamento : EntityBase
{
    private readonly List<Parcela> _parcelas = [];

    public string Descricao { get; private set; } = string.Empty;
    public decimal ValorTotal { get; private set; }
    public int NumeroParcelas { get; private set; }
    public DateOnly DataCompra { get; private set; }
    public int DiaVencimentoParcela { get; private set; }
    public ICollection<Parcela> Parcelas => _parcelas;

    private Parcelamento() { }

    public static Parcelamento Criar(
        Guid usuarioId,
        string descricao,
        decimal valorTotal,
        int numeroParcelas,
        DateOnly dataCompra,
        int diaVencimentoParcela)
    {
        if (string.IsNullOrWhiteSpace(descricao))
            throw new ArgumentException("Descrição é obrigatória.", nameof(descricao));

        if (valorTotal <= 0)
            throw new ArgumentException("Valor total deve ser maior que zero.", nameof(valorTotal));

        if (numeroParcelas < 1)
            throw new ArgumentException("Número de parcelas deve ser pelo menos 1.", nameof(numeroParcelas));

        if (diaVencimentoParcela is < 1 or > 28)
            throw new ArgumentException("Dia de vencimento deve estar entre 1 e 28.", nameof(diaVencimentoParcela));

        var parcelamento = new Parcelamento
        {
            UsuarioId = usuarioId,
            Descricao = descricao.Trim(),
            ValorTotal = valorTotal,
            NumeroParcelas = numeroParcelas,
            DataCompra = dataCompra,
            DiaVencimentoParcela = diaVencimentoParcela
        };

        parcelamento.GerarParcelas();
        return parcelamento;
    }

    public void CancelarParcelasFuturas(DateOnly dataReferencia)
    {
        foreach (var parcela in _parcelas.Where(p => p.EhFutura(dataReferencia) && p.Status == StatusItem.Ativa))
        {
            parcela.Cancelar();
        }
    }

    private void GerarParcelas()
    {
        var valorBase = Math.Floor(ValorTotal / NumeroParcelas * 100) / 100;
        var resto = ValorTotal - valorBase * NumeroParcelas;

        for (var i = 0; i < NumeroParcelas; i++)
        {
            var valor = valorBase + (i == NumeroParcelas - 1 ? resto : 0);
            var mesOffset = DataCompra.Day <= DiaVencimentoParcela ? i : i + 1;
            var dataBase = dataCompraPrimeiroVencimento().AddMonths(mesOffset);

            _parcelas.Add(Parcela.Criar(Id, i + 1, valor, dataBase));
        }
    }

    private DateOnly dataCompraPrimeiroVencimento()
    {
        var dia = Math.Min(DiaVencimentoParcela, DateTime.DaysInMonth(DataCompra.Year, DataCompra.Month));
        return new DateOnly(DataCompra.Year, DataCompra.Month, dia);
    }
}
