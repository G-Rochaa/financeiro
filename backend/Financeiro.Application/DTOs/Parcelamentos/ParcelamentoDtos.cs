using System.ComponentModel.DataAnnotations;

using Financeiro.Domain.Enums;

namespace Financeiro.Application.DTOs.Parcelamentos;

public record CriarParcelamentoRequisicao(
    [Required(ErrorMessage = "Descrição é obrigatória.")]
    [StringLength(LimitesEntrada.DescricaoMaximo, ErrorMessage = "Descrição deve ter no máximo {1} caracteres.")]
    string Descricao,
    [Range(LimitesEntrada.ValorMinimo, LimitesEntrada.ValorMaximo, ErrorMessage = "Valor fora do intervalo permitido.")]
    decimal ValorTotal,
    [Range(LimitesEntrada.ParcelasMinimo, LimitesEntrada.ParcelasMaximo, ErrorMessage = "Número de parcelas deve estar entre {1} e {2}.")]
    int NumeroParcelas,
    DateOnly DataCompra,
    [Range(LimitesEntrada.DiaReferenciaMinimo, LimitesEntrada.DiaReferenciaMaximo, ErrorMessage = "Dia deve estar entre {1} e {2}.")]
    int DiaVencimentoParcela,
    /// <summary>Opcional (§4.3). Se omitida, a primeira parcela é derivada de DataCompra + DiaVencimentoParcela.</summary>
    DateOnly? DataPrimeiraParcela = null);

public record ParcelaResposta(int Numero, decimal Valor, DateOnly DataVencimento, StatusItem Status);
public record ParcelamentoResposta(
    Guid Id,
    string Descricao,
    decimal ValorTotal,
    int NumeroParcelas,
    DateOnly DataCompra,
    int DiaVencimentoParcela,
    IReadOnlyList<ParcelaResposta> Parcelas);
