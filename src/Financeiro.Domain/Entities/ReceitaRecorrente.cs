using Financeiro.Domain.Enums;

namespace Financeiro.Domain.Entities;

public class ReceitaRecorrente : EntityBase
{
    public string Descricao { get; private set; } = string.Empty;
    public string? Categoria { get; private set; }
    public decimal Valor { get; private set; }
    public int DiaReferencia { get; private set; }
    public FrequenciaRecorrencia Frequencia { get; private set; }
    public DateOnly DataInicio { get; private set; }
    public DateOnly? DataFim { get; private set; }
    public bool Ativa { get; private set; }

    private ReceitaRecorrente() { }

    public static ReceitaRecorrente Criar(
        Guid usuarioId,
        string descricao,
        decimal valor,
        int diaReferencia,
        DateOnly dataInicio,
        DateOnly? dataFim = null,
        string? categoria = null)
    {
        Validar(descricao, valor, diaReferencia, dataInicio, dataFim);

        return new ReceitaRecorrente
        {
            UsuarioId = usuarioId,
            Descricao = descricao.Trim(),
            Valor = valor,
            DiaReferencia = diaReferencia,
            Frequencia = FrequenciaRecorrencia.Mensal,
            DataInicio = dataInicio,
            DataFim = dataFim,
            Categoria = string.IsNullOrWhiteSpace(categoria) ? null : categoria.Trim(),
            Ativa = true
        };
    }

    public void Atualizar(string descricao, decimal valor, int diaReferencia, DateOnly dataInicio, DateOnly? dataFim, string? categoria)
    {
        Validar(descricao, valor, diaReferencia, dataInicio, dataFim);

        Descricao = descricao.Trim();
        Valor = valor;
        DiaReferencia = diaReferencia;
        DataInicio = dataInicio;
        DataFim = dataFim;
        Categoria = string.IsNullOrWhiteSpace(categoria) ? null : categoria.Trim();
    }

    public void Desativar() => Ativa = false;

    private static void Validar(string descricao, decimal valor, int diaReferencia, DateOnly dataInicio, DateOnly? dataFim)
    {
        if (string.IsNullOrWhiteSpace(descricao))
            throw new ArgumentException("Descrição é obrigatória.", nameof(descricao));

        if (valor <= 0)
            throw new ArgumentException("Valor deve ser maior que zero.", nameof(valor));

        if (diaReferencia is < 1 or > 28)
            throw new ArgumentException("Dia de referência deve estar entre 1 e 28.", nameof(diaReferencia));

        if (dataFim.HasValue && dataFim.Value < dataInicio)
            throw new ArgumentException("Data fim não pode ser anterior à data início.", nameof(dataFim));
    }
}
