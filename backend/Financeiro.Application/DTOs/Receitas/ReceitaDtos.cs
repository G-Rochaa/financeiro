namespace Financeiro.Application.DTOs.Receitas;

public record CriarReceitaRequest(string Descricao, decimal Valor, DateOnly DataPrevista, string? Categoria);
public record AtualizarReceitaRequest(string Descricao, decimal Valor, DateOnly DataPrevista, string? Categoria);
public record ReceitaResponse(Guid Id, string Descricao, decimal Valor, DateOnly DataPrevista, string? Categoria, string Status);

public record CriarReceitaRecorrenteRequest(
    string Descricao,
    decimal Valor,
    int DiaReferencia,
    DateOnly DataInicio,
    DateOnly? DataFim,
    string? Categoria);

public record AtualizarReceitaRecorrenteRequest(
    string Descricao,
    decimal Valor,
    int DiaReferencia,
    DateOnly DataInicio,
    DateOnly? DataFim,
    string? Categoria);

public record ReceitaRecorrenteResponse(
    Guid Id,
    string Descricao,
    decimal Valor,
    int DiaReferencia,
    DateOnly DataInicio,
    DateOnly? DataFim,
    string? Categoria,
    bool Ativa);
