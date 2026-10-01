using Financeiro.Domain.Enums;

namespace Financeiro.Domain.Entities;

public class Parcelamento : EntidadeBase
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
        int diaVencimentoParcela,
        DateOnly? dataPrimeiraParcela = null)
    {
        if (string.IsNullOrWhiteSpace(descricao))
            throw new DominioException("Descrição é obrigatória.");

        if (valorTotal <= 0)
            throw new DominioException("Valor total deve ser maior que zero.");

        if (numeroParcelas < 1)
            throw new DominioException("Número de parcelas deve ser pelo menos 1.");

        if (diaVencimentoParcela is < 1 or > 28)
            throw new DominioException("Dia de vencimento deve estar entre 1 e 28.");

        if (dataPrimeiraParcela.HasValue && dataPrimeiraParcela.Value < dataCompra)
            throw new DominioException("Data da primeira parcela não pode ser anterior à data da compra.");

        var parcelamento = new Parcelamento
        {
            UsuarioId = usuarioId,
            Descricao = descricao.Trim(),
            ValorTotal = valorTotal,
            NumeroParcelas = numeroParcelas,
            DataCompra = dataCompra,
            DiaVencimentoParcela = diaVencimentoParcela
        };

        parcelamento.GerarParcelas(dataPrimeiraParcela);
        return parcelamento;
    }

    public void CancelarParcelasFuturas(DateOnly dataReferencia)
    {
        foreach (var parcela in _parcelas.Where(p => p.EhFutura(dataReferencia) && p.Status == StatusItem.Ativa))
        {
            parcela.Cancelar();
        }
    }

    private void GerarParcelas(DateOnly? dataPrimeiraParcela)
    {
        var valorBase = Math.Floor(ValorTotal / NumeroParcelas * 100) / 100;
        var resto = ValorTotal - valorBase * NumeroParcelas;
        var primeira = ResolverPrimeiraDataVencimento(dataPrimeiraParcela);

        for (var i = 0; i < NumeroParcelas; i++)
        {
            var valor = valorBase + (i == NumeroParcelas - 1 ? resto : 0);
            _parcelas.Add(Parcela.Criar(Id, i + 1, valor, primeira.AddMonths(i)));
        }
    }

    /// <summary>
    /// Com <paramref name="dataPrimeiraParcela"/>: usa o mês/ano informados e o dia de vencimento.
    /// Sem ela: comportamento legado a partir de <see cref="DataCompra"/>.
    /// </summary>
    private DateOnly ResolverPrimeiraDataVencimento(DateOnly? dataPrimeiraParcela)
    {
        if (dataPrimeiraParcela.HasValue)
        {
            var baseData = dataPrimeiraParcela.Value;
            var dia = Math.Min(DiaVencimentoParcela, DateTime.DaysInMonth(baseData.Year, baseData.Month));
            return new DateOnly(baseData.Year, baseData.Month, dia);
        }

        var mesOffset = DataCompra.Day <= DiaVencimentoParcela ? 0 : 1;
        var referencia = DataCompra.AddMonths(mesOffset);
        var diaLegado = Math.Min(DiaVencimentoParcela, DateTime.DaysInMonth(referencia.Year, referencia.Month));
        return new DateOnly(referencia.Year, referencia.Month, diaLegado);
    }
}
