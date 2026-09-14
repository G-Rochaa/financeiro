using Financeiro.Domain.Enums;
using Financeiro.Domain.ValueObjects;

namespace Financeiro.Domain.Projecao;

public sealed class MotorProjecaoFinanceira : IMotorProjecaoFinanceira
{
    public ProjecaoFinanceira Projetar(ContextoProjecao contexto)
    {
        var meses = new List<MesProjecao>();
        var saldo = contexto.SaldoDisponivelInicial;
        var mesAtual = contexto.MesInicial;

        for (var i = 0; i < contexto.QuantidadeMeses; i++)
        {
            var fluxosDoMes = contexto.Fluxos.Where(f => f.Mes.Equals(mesAtual)).ToList();
            var receitas = fluxosDoMes.Where(f => f.Tipo == TipoFluxoCaixa.Receita).Sum(f => f.Valor);
            var despesas = fluxosDoMes.Where(f => f.Tipo == TipoFluxoCaixa.Despesa).Sum(f => f.Valor);
            var saldoInicial = saldo;
            var saldoFinal = saldoInicial + receitas - despesas;
            var sobra = receitas - despesas;

            var classificacao = ClassificarSaldo(saldoFinal, contexto.SaldoMinimoDesejado);
            var abaixoMinimo = saldoFinal < contexto.SaldoMinimoDesejado;
            var precisariaReserva = saldoFinal < 0;

            meses.Add(new MesProjecao(
                mesAtual,
                saldoInicial,
                receitas,
                despesas,
                saldoFinal,
                sobra,
                classificacao,
                abaixoMinimo,
                precisariaReserva));

            saldo = saldoFinal;
            mesAtual = mesAtual.Proximo();
        }

        var menor = meses.MinBy(m => m.SaldoFinal)!;
        var maiorSobra = meses.MaxBy(m => m.SobraDoMes)!;

        return new ProjecaoFinanceira(
            meses,
            contexto.SaldoDisponivelInicial,
            meses[^1].SaldoFinal,
            menor.SaldoFinal,
            menor.Mes,
            maiorSobra.SobraDoMes,
            maiorSobra.Mes,
            contexto.ReservaAtual,
            contexto.SaldoMinimoDesejado,
            meses.Where(m => m.AbaixoSaldoMinimo).Select(m => m.Mes).ToList(),
            meses.Where(m => m.PrecisariaUsarReserva).Select(m => m.Mes).ToList());
    }

    public ComparacaoProjecao Comparar(ContextoProjecao contextoAtual, ContextoProjecao contextoSimulado)
    {
        var atual = Projetar(contextoAtual);
        var simulada = Projetar(contextoSimulado);

        var afetaMinimo = simulada.MesesAbaixoSaldoMinimo.Count > atual.MesesAbaixoSaldoMinimo.Count
            || simulada.MenorSaldo < atual.MenorSaldo && simulada.MenorSaldo < contextoAtual.SaldoMinimoDesejado;

        var precisariaReserva = simulada.MesesPrecisariaUsarReserva.Count > atual.MesesPrecisariaUsarReserva.Count;

        return new ComparacaoProjecao(
            atual,
            simulada,
            simulada.MenorSaldo - atual.MenorSaldo,
            simulada.SaldoFinal - atual.SaldoFinal,
            afetaMinimo,
            precisariaReserva);
    }

    private static ClassificacaoSaldo ClassificarSaldo(decimal saldoFinal, decimal saldoMinimo)
    {
        if (saldoFinal < saldoMinimo)
            return ClassificacaoSaldo.AbaixoReservaMinima;

        if (saldoFinal < saldoMinimo * 1.5m)
            return ClassificacaoSaldo.Apertado;

        if (saldoFinal < saldoMinimo * 3m)
            return ClassificacaoSaldo.Saudavel;

        return ClassificacaoSaldo.SobraAlta;
    }
}
