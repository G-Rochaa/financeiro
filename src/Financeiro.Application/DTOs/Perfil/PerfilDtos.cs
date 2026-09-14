namespace Financeiro.Application.DTOs.Perfil;

public record PerfilFinanceiroResponse(
    decimal SaldoDisponivel,
    decimal SaldoMinimoDesejado,
    DateTime DataAtualizacaoSaldo,
    ReservaResponse Reserva,
    decimal PatrimonioLiquido);

public record ReservaResponse(
    decimal ValorAtual,
    decimal? Meta,
    decimal? ProgressoMetaPercentual);

public record AtualizarPerfilRequest(
    decimal? SaldoDisponivel,
    decimal? SaldoMinimoDesejado,
    decimal? ReservaMeta);

public record RegistrarMovimentacaoReservaRequest(
    string Tipo,
    decimal Valor,
    DateOnly Data,
    string? Descricao);

public record MovimentacaoReservaResponse(
    Guid Id,
    string Tipo,
    decimal Valor,
    DateOnly Data,
    string? Descricao);
