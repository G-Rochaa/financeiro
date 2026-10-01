using Financeiro.Domain.Enums;

namespace Financeiro.Domain.Entities;

public class Receita : EntidadeBase
{
    public string Descricao { get; private set; } = string.Empty;
    public string? Categoria { get; private set; }
    public decimal Valor { get; private set; }
    public DateOnly DataPrevista { get; private set; }
    public StatusItem Status { get; private set; }

    private Receita() { }

    public static Receita Criar(Guid usuarioId, string descricao, decimal valor, DateOnly dataPrevista, string? categoria = null)
    {
        ValidarDescricaoValor(descricao, valor);

        return new Receita
        {
            UsuarioId = usuarioId,
            Descricao = descricao.Trim(),
            Valor = valor,
            DataPrevista = dataPrevista,
            Categoria = NormalizarCategoria(categoria),
            Status = StatusItem.Ativa
        };
    }

    public void Atualizar(string descricao, decimal valor, DateOnly dataPrevista, string? categoria)
    {
        ValidarDescricaoValor(descricao, valor);

        Descricao = descricao.Trim();
        Valor = valor;
        DataPrevista = dataPrevista;
        Categoria = NormalizarCategoria(categoria);
    }

    public void Concluir()
    {
        if (Status != StatusItem.Ativa)
            throw new DominioException("Somente receitas ativas podem ser concluídas.");

        Status = StatusItem.Concluida;
    }

    public void Cancelar()
    {
        if (Status == StatusItem.Concluida)
            throw new DominioException("Receitas concluídas não podem ser canceladas.");

        Status = StatusItem.Cancelada;
    }

    private static void ValidarDescricaoValor(string descricao, decimal valor)
    {
        if (string.IsNullOrWhiteSpace(descricao))
            throw new DominioException("Descrição é obrigatória.");

        if (valor <= 0)
            throw new DominioException("Valor deve ser maior que zero.");
    }

    private static string? NormalizarCategoria(string? categoria) =>
        string.IsNullOrWhiteSpace(categoria) ? null : categoria.Trim();
}
