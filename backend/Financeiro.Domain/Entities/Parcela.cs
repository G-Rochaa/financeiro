using Financeiro.Domain.Enums;

namespace Financeiro.Domain.Entities;

public class Parcela
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid ParcelamentoId { get; private set; }
    public int Numero { get; private set; }
    public decimal Valor { get; private set; }
    public DateOnly DataVencimento { get; private set; }
    public StatusItem Status { get; private set; }

    private Parcela() { }

    public static Parcela Criar(Guid parcelamentoId, int numero, decimal valor, DateOnly dataVencimento)
    {
        if (numero < 1)
            throw new ArgumentException("Número da parcela inválido.", nameof(numero));

        if (valor <= 0)
            throw new ArgumentException("Valor da parcela deve ser maior que zero.", nameof(valor));

        return new Parcela
        {
            ParcelamentoId = parcelamentoId,
            Numero = numero,
            Valor = valor,
            DataVencimento = dataVencimento,
            Status = StatusItem.Ativa
        };
    }

    public static Parcela CriarSimulada(int numero, decimal valor, DateOnly dataVencimento) =>
        Criar(Guid.Empty, numero, valor, dataVencimento);

    public void Concluir()
    {
        if (Status != StatusItem.Ativa)
            throw new InvalidOperationException("Somente parcelas ativas podem ser concluídas.");

        Status = StatusItem.Concluida;
    }

    public void Cancelar()
    {
        if (Status == StatusItem.Concluida)
            throw new InvalidOperationException("Parcelas concluídas são imutáveis.");

        Status = StatusItem.Cancelada;
    }

    public bool EhFutura(DateOnly dataReferencia) => DataVencimento >= dataReferencia;

    public bool EhPassada(DateOnly dataReferencia) => DataVencimento < dataReferencia;
}
