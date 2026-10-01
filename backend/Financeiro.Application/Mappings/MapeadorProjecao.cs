using Financeiro.Application.DTOs.Projecao;
using Financeiro.Domain.ValueObjects;

namespace Financeiro.Application.Mappings;

public static class MapeadorProjecao
{
    public static ProjecaoResposta MapearParaResposta(ProjecaoFinanceira projecao) =>
        new(
            projecao.SaldoInicial,
            projecao.SaldoFinal,
            projecao.MenorSaldo,
            projecao.MesMenorSaldo.ToString(),
            projecao.MaiorSobra,
            projecao.MesMaiorSobra.ToString(),
            projecao.ReservaAtual,
            projecao.SaldoMinimoDesejado,
            projecao.MesesAbaixoSaldoMinimo.Select(m => m.ToString()).ToList(),
            projecao.MesesPrecisariaUsarReserva.Select(m => m.ToString()).ToList(),
            projecao.Meses.Select(MapearMes).ToList());

    public static MesProjecaoResposta MapearMes(MesProjecao mes) =>
        new(
            mes.Mes.ToString(),
            mes.SaldoInicial,
            mes.TotalReceitas,
            mes.TotalDespesas,
            mes.SaldoFinal,
            mes.SobraDoMes,
            mes.MenorSaldo,
            mes.Classificacao.ToString(),
            mes.AbaixoSaldoMinimo,
            mes.PrecisariaUsarReserva,
            mes.Eventos.Select(e => new EventoFluxoResposta(
                e.DataOcorrencia.ToString("yyyy-MM-dd"),
                e.Descricao,
                e.Tipo.ToString(),
                e.Valor,
                e.SaldoApos,
                e.Origem,
                e.Simulado)).ToList());

    public static ComparacaoProjecaoResposta MapearParaResposta(ComparacaoProjecao comparacao) =>
        new(
            MapearParaResposta(comparacao.ProjecaoAtual),
            MapearParaResposta(comparacao.ProjecaoComSimulacao),
            comparacao.ImpactoMenorSaldo,
            comparacao.ImpactoSaldoFinal,
            comparacao.CompraAfetaSaldoMinimo,
            comparacao.CompraPrecisariaUsarReserva);
}
