namespace Financeiro.Application.DTOs.Despesas;

public record CriarDespesaRequest(string Descricao, decimal Valor, DateOnly DataPrevista, string? Categoria);
public record AtualizarDespesaRequest(string Descricao, decimal Valor, DateOnly DataPrevista, string? Categoria);
public record DespesaResponse(Guid Id, string Descricao, decimal Valor, DateOnly DataPrevista, string? Categoria, string Status);

public record CriarDespesaRecorrenteRequest(
    string Descricao,
    decimal Valor,
    int DiaReferencia,
    DateOnly DataInicio,
    DateOnly? DataFim,
    string? Categoria);

public record AtualizarDespesaRecorrenteRequest(
    string Descricao,
    decimal Valor,
    int DiaReferencia,
    DateOnly DataInicio,
    DateOnly? DataFim,
    string? Categoria);

public record DespesaRecorrenteResponse(
    Guid Id,
    string Descricao,
    decimal Valor,
    int DiaReferencia,
    DateOnly DataInicio,
    DateOnly? DataFim,
    string? Categoria,
    bool Ativa);
