namespace Financeiro.Application.DTOs.AportesRecorrentes;

public record AporteRecorrenteResponse(
    Guid Id,
    string Descricao,
    decimal Valor,
    int DiaReferencia,
    DateOnly DataInicio,
    DateOnly? DataFim,
    bool Ativa);

public record CriarAporteRecorrenteRequest(
    string Descricao,
    decimal Valor,
    int DiaReferencia,
    DateOnly DataInicio,
    DateOnly? DataFim = null);

public record AtualizarAporteRecorrenteRequest(
    string Descricao,
    decimal Valor,
    int DiaReferencia,
    DateOnly DataInicio,
    DateOnly? DataFim = null);
