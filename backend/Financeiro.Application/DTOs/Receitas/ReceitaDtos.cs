using System.ComponentModel.DataAnnotations;

using Financeiro.Domain.Enums;

namespace Financeiro.Application.DTOs.Receitas;

public record CriarReceitaRequisicao(
    [Required(ErrorMessage = "Descrição é obrigatória.")]
    [StringLength(LimitesEntrada.DescricaoMaximo, ErrorMessage = "Descrição deve ter no máximo {1} caracteres.")]
    string Descricao,
    [Range(LimitesEntrada.ValorMinimo, LimitesEntrada.ValorMaximo, ErrorMessage = "Valor fora do intervalo permitido.")]
    decimal Valor,
    DateOnly DataPrevista,
    [StringLength(LimitesEntrada.CategoriaMaximo, ErrorMessage = "Categoria deve ter no máximo {1} caracteres.")]
    string? Categoria);

public record AtualizarReceitaRequisicao(
    [Required(ErrorMessage = "Descrição é obrigatória.")]
    [StringLength(LimitesEntrada.DescricaoMaximo, ErrorMessage = "Descrição deve ter no máximo {1} caracteres.")]
    string Descricao,
    [Range(LimitesEntrada.ValorMinimo, LimitesEntrada.ValorMaximo, ErrorMessage = "Valor fora do intervalo permitido.")]
    decimal Valor,
    DateOnly DataPrevista,
    [StringLength(LimitesEntrada.CategoriaMaximo, ErrorMessage = "Categoria deve ter no máximo {1} caracteres.")]
    string? Categoria);

public record ReceitaResposta(Guid Id, string Descricao, decimal Valor, DateOnly DataPrevista, string? Categoria, StatusItem Status);

public record CriarReceitaRecorrenteRequisicao(
    [Required(ErrorMessage = "Descrição é obrigatória.")]
    [StringLength(LimitesEntrada.DescricaoMaximo, ErrorMessage = "Descrição deve ter no máximo {1} caracteres.")]
    string Descricao,
    [Range(LimitesEntrada.ValorMinimo, LimitesEntrada.ValorMaximo, ErrorMessage = "Valor fora do intervalo permitido.")]
    decimal Valor,
    [Range(LimitesEntrada.DiaReferenciaMinimo, LimitesEntrada.DiaReferenciaMaximo, ErrorMessage = "Dia deve estar entre {1} e {2}.")]
    int DiaReferencia,
    DateOnly DataInicio,
    DateOnly? DataFim,
    [StringLength(LimitesEntrada.CategoriaMaximo, ErrorMessage = "Categoria deve ter no máximo {1} caracteres.")]
    string? Categoria);

public record AtualizarReceitaRecorrenteRequisicao(
    [Required(ErrorMessage = "Descrição é obrigatória.")]
    [StringLength(LimitesEntrada.DescricaoMaximo, ErrorMessage = "Descrição deve ter no máximo {1} caracteres.")]
    string Descricao,
    [Range(LimitesEntrada.ValorMinimo, LimitesEntrada.ValorMaximo, ErrorMessage = "Valor fora do intervalo permitido.")]
    decimal Valor,
    [Range(LimitesEntrada.DiaReferenciaMinimo, LimitesEntrada.DiaReferenciaMaximo, ErrorMessage = "Dia deve estar entre {1} e {2}.")]
    int DiaReferencia,
    DateOnly DataInicio,
    DateOnly? DataFim,
    [StringLength(LimitesEntrada.CategoriaMaximo, ErrorMessage = "Categoria deve ter no máximo {1} caracteres.")]
    string? Categoria);

public record ReceitaRecorrenteResposta(
    Guid Id,
    string Descricao,
    decimal Valor,
    int DiaReferencia,
    DateOnly DataInicio,
    DateOnly? DataFim,
    string? Categoria,
    bool Ativa);
