using Financeiro.Domain.Enums;

namespace Financeiro.Domain.Entities;

public class MovimentacaoReserva : EntidadeBase
{
    public TipoMovimentacaoReserva Tipo { get; private set; }
    public decimal Valor { get; private set; }
    public DateOnly Data { get; private set; }
    public string? Descricao { get; private set; }

    private MovimentacaoReserva() { }

    public static MovimentacaoReserva Criar(Guid usuarioId, TipoMovimentacaoReserva tipo, decimal valor, DateOnly data, string? descricao = null)
    {
        if (valor <= 0)
            throw new DominioException("Valor deve ser maior que zero.");

        return new MovimentacaoReserva
        {
            UsuarioId = usuarioId,
            Tipo = tipo,
            Valor = valor,
            Data = data,
            Descricao = string.IsNullOrWhiteSpace(descricao) ? null : descricao.Trim()
        };
    }
}
