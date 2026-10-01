using System.ComponentModel.DataAnnotations;
using Financeiro.Domain.Enums;

namespace Financeiro.Application.DTOs.Perfil;

public record PerfilFinanceiroResposta(
    decimal SaldoDisponivel,
    decimal SaldoMinimoDesejado,
    DateTime DataAtualizacaoSaldo,
    ReservaResposta Reserva,
    decimal PatrimonioLiquido);

public record ReservaResposta(
    decimal ValorAtual,
    decimal? Meta,
    decimal? ProgressoMetaPercentual);

public record AtualizarPerfilRequisicao(
    [Range(0, LimitesEntrada.ValorMaximo, ErrorMessage = "Saldo fora do intervalo permitido.")]
    decimal? SaldoDisponivel,
    [Range(0, LimitesEntrada.ValorMaximo, ErrorMessage = "Saldo mínimo fora do intervalo permitido.")]
    decimal? SaldoMinimoDesejado,
    [Range(0, LimitesEntrada.ValorMaximo, ErrorMessage = "Meta fora do intervalo permitido.")]
    decimal? ReservaMeta);

public record RegistrarMovimentacaoReservaRequisicao(
    [EnumDataType(typeof(TipoMovimentacaoReserva), ErrorMessage = "Tipo inválido. Use Aporte ou Retirada.")]
    TipoMovimentacaoReserva Tipo,
    [Range(LimitesEntrada.ValorMinimo, LimitesEntrada.ValorMaximo, ErrorMessage = "Valor fora do intervalo permitido.")]
    decimal Valor,
    DateOnly Data,
    [StringLength(LimitesEntrada.DescricaoMaximo, ErrorMessage = "Descrição deve ter no máximo {1} caracteres.")]
    string? Descricao);

public record MovimentacaoReservaResposta(
    Guid Id,
    TipoMovimentacaoReserva Tipo,
    decimal Valor,
    DateOnly Data,
    string? Descricao);
