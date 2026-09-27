namespace Financeiro.Application.DTOs.Projecao;

public record ProjecaoResponse(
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
    IReadOnlyList<MesProjecaoResponse> Meses);

public record EventoFluxoResponse(
    string DataOcorrencia,
    string Descricao,
    string Tipo,
    decimal Valor,
    decimal SaldoCorrido,
    string Origem,
    bool Simulado);

public record MesProjecaoResponse(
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
    IReadOnlyList<EventoFluxoResponse> Eventos);

public record DashboardResponse(
    decimal RendaMensalRecorrente,
    decimal SaldoDisponivel,
    decimal GastosFixosRecorrentes,
    decimal ParcelasDoMes,
    int QuantidadeDespesasRecorrentes,
    int QuantidadeParcelamentosAtivos,
    int ItensAtrasados,
    ProjecaoResponse Projecao,
    FluxoMesResponse FluxoMesAtual,
    ReservaDashboardResponse Reserva);

public record FluxoMesResponse(
    decimal Receitas,
    decimal GastosFixos,
    decimal GastosVariaveis,
    decimal Parcelas,
    decimal Resultado);

/// <summary>Balde da reserva — sem misturar com o piso da conta (SaldoMinimoDesejado).</summary>
public record ReservaDashboardResponse(
    decimal ValorAtual,
    decimal? Meta,
    decimal? ProgressoMetaPercentual);

public record SimularCompraRequest(
    string Descricao,
    decimal ValorTotal,
    int NumeroParcelas,
    DateOnly DataCompra,
    int DiaVencimentoParcela);

public record ComparacaoProjecaoResponse(
    ProjecaoResponse ProjecaoAtual,
    ProjecaoResponse ProjecaoComSimulacao,
    decimal ImpactoMenorSaldo,
    decimal ImpactoSaldoFinal,
    bool CompraAfetaSaldoMinimo,
    bool CompraPrecisariaUsarReserva);
