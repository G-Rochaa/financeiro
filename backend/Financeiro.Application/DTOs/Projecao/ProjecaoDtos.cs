using System.ComponentModel.DataAnnotations;

namespace Financeiro.Application.DTOs.Projecao;

public record ProjecaoResposta(
    decimal SaldoInicial,
    decimal SaldoFinal,
    decimal MenorSaldo,
    string MesMenorSaldo,
    decimal MaiorSobra,
    string MesMaiorSobra,
    decimal ReservaAtual,
    decimal SaldoMinimoDesejado,
    IReadOnlyList<string> MesesAbaixoSaldoMinimo,
    IReadOnlyList<string> MesesPrecisariaUsarReserva,
    IReadOnlyList<MesProjecaoResposta> Meses);

public record EventoFluxoResposta(
    string DataOcorrencia,
    string Descricao,
    string Tipo,
    decimal Valor,
    decimal SaldoCorrido,
    string Origem,
    bool Simulado);

public record MesProjecaoResposta(
    string Mes,
    decimal SaldoInicial,
    decimal TotalReceitas,
    decimal TotalDespesas,
    decimal SaldoFinal,
    decimal SobraDoMes,
    decimal MenorSaldo,
    string Classificacao,
    bool AbaixoSaldoMinimo,
    bool PrecisariaUsarReserva,
    IReadOnlyList<EventoFluxoResposta> Eventos);

public record DashboardResposta(
    decimal RendaMensalRecorrente,
    decimal SaldoDisponivel,
    decimal GastosFixosRecorrentes,
    decimal ParcelasDoMes,
    int QuantidadeDespesasRecorrentes,
    int QuantidadeParcelamentosAtivos,
    int ItensAtrasados,
    ProjecaoResposta Projecao,
    FluxoMesResposta FluxoMesAtual,
    ReservaDashboardResposta Reserva);

public record FluxoMesResposta(
    decimal Receitas,
    decimal GastosFixos,
    decimal GastosVariaveis,
    decimal Parcelas,
    decimal Aportes,
    /// <summary>Receitas menos despesas de consumo. Aportes à reserva são transferência e não entram aqui.</summary>
    decimal Resultado);

/// <summary>Só o balde da reserva (sem o piso da conta).</summary>
public record ReservaDashboardResposta(
    decimal ValorAtual,
    decimal? Meta,
    decimal? ProgressoMetaPercentual);

public record SimularCompraRequisicao(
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

public record ComparacaoProjecaoResposta(
    ProjecaoResposta ProjecaoAtual,
    ProjecaoResposta ProjecaoComSimulacao,
    decimal ImpactoMenorSaldo,
    decimal ImpactoSaldoFinal,
    bool CompraAfetaSaldoMinimo,
    bool CompraPrecisariaUsarReserva);
