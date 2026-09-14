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

public record MesProjecaoResponse(
    string Mes,
    decimal SaldoInicial,
    decimal TotalReceitas,
    decimal TotalDespesas,
    decimal SaldoFinal,
    decimal SobraDoMes,
    string Classificacao,
    bool AbaixoSaldoMinimo,
    bool PrecisariaUsarReserva);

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

public record ReservaDashboardResponse(
    decimal ValorAtual,
    decimal? Meta,
    decimal? ProgressoMetaPercentual,
    decimal SaldoMinimoDesejado);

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
