using Financeiro.Application.DTOs.Projecao;
using Financeiro.Domain.Enums;
using Financeiro.Domain.ValueObjects;

namespace Financeiro.Application.Mappings;

public static class ProjecaoMapper
{
    public static ProjecaoResponse ToResponse(ProjecaoFinanceira projecao) =>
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
            projecao.Meses.Select(ToMesResponse).ToList());

    public static MesProjecaoResponse ToMesResponse(MesProjecao mes) =>
        new(
            mes.Mes.ToString(),
            mes.SaldoInicial,
            mes.TotalReceitas,
            mes.TotalDespesas,
            mes.SaldoFinal,
            mes.SobraDoMes,
            mes.Classificacao.ToString(),
            mes.AbaixoSaldoMinimo,
            mes.PrecisariaUsarReserva);

    public static ComparacaoProjecaoResponse ToResponse(ComparacaoProjecao comparacao) =>
        new(
            ToResponse(comparacao.ProjecaoAtual),
            ToResponse(comparacao.ProjecaoComSimulacao),
            comparacao.ImpactoMenorSaldo,
            comparacao.ImpactoSaldoFinal,
            comparacao.CompraAfetaSaldoMinimo,
            comparacao.CompraPrecisariaUsarReserva);
}
