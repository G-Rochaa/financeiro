using System.ComponentModel.DataAnnotations;

namespace Financeiro.Application.DTOs.AportesRecorrentes;

public record AporteRecorrenteResposta(
    Guid Id,
    string Descricao,
    decimal Valor,
    int DiaReferencia,
    DateOnly DataInicio,
    DateOnly? DataFim,
    bool Ativa);

public record CriarAporteRecorrenteRequisicao(
    [Required(ErrorMessage = "Descrição é obrigatória.")]
    [StringLength(LimitesEntrada.DescricaoMaximo, ErrorMessage = "Descrição deve ter no máximo {1} caracteres.")]
    string Descricao,
    [Range(LimitesEntrada.ValorMinimo, LimitesEntrada.ValorMaximo, ErrorMessage = "Valor fora do intervalo permitido.")]
    decimal Valor,
    [Range(LimitesEntrada.DiaReferenciaMinimo, LimitesEntrada.DiaReferenciaMaximo, ErrorMessage = "Dia deve estar entre {1} e {2}.")]
    int DiaReferencia,
    DateOnly DataInicio,
    DateOnly? DataFim = null);

public record AtualizarAporteRecorrenteRequisicao(
    [Required(ErrorMessage = "Descrição é obrigatória.")]
    [StringLength(LimitesEntrada.DescricaoMaximo, ErrorMessage = "Descrição deve ter no máximo {1} caracteres.")]
    string Descricao,
    [Range(LimitesEntrada.ValorMinimo, LimitesEntrada.ValorMaximo, ErrorMessage = "Valor fora do intervalo permitido.")]
    decimal Valor,
    [Range(LimitesEntrada.DiaReferenciaMinimo, LimitesEntrada.DiaReferenciaMaximo, ErrorMessage = "Dia deve estar entre {1} e {2}.")]
    int DiaReferencia,
    DateOnly DataInicio,
    DateOnly? DataFim = null);
