using System.ComponentModel.DataAnnotations;
using Financeiro.Domain.Enums;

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
    [Range(0, LimitesEntrada.ValorMaximo, ErrorMessage = "Saldo fora do intervalo permitido.")]
    decimal? SaldoDisponivel,
    [Range(0, LimitesEntrada.ValorMaximo, ErrorMessage = "Saldo mínimo fora do intervalo permitido.")]
    decimal? SaldoMinimoDesejado,
    [Range(0, LimitesEntrada.ValorMaximo, ErrorMessage = "Meta fora do intervalo permitido.")]
    decimal? ReservaMeta);

public record RegistrarMovimentacaoReservaRequest(
    [EnumDataType(typeof(TipoMovimentacaoReserva), ErrorMessage = "Tipo inválido. Use Aporte ou Retirada.")]
    TipoMovimentacaoReserva Tipo,
    [Range(LimitesEntrada.ValorMinimo, LimitesEntrada.ValorMaximo, ErrorMessage = "Valor fora do intervalo permitido.")]
    decimal Valor,
    DateOnly Data,
    [StringLength(LimitesEntrada.DescricaoMaximo, ErrorMessage = "Descrição deve ter no máximo {1} caracteres.")]
    string? Descricao);

public record MovimentacaoReservaResponse(
    Guid Id,
    TipoMovimentacaoReserva Tipo,
    decimal Valor,
    DateOnly Data,
    string? Descricao);
