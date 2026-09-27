using Financeiro.Domain.Enums;
using Financeiro.Domain.ValueObjects;

namespace Financeiro.Domain.Projecao;

public sealed class MotorProjecaoFinanceira : IMotorProjecaoFinanceira
{
    public ProjecaoFinanceira Projetar(ContextoProjecao contexto)
    {
        var meses = new List<MesProjecao>(contexto.QuantidadeMeses);
        var saldo = contexto.SaldoDisponivelInicial;
        var mesAtual = contexto.MesInicial;

        for (var i = 0; i < contexto.QuantidadeMeses; i++)
        {
            var eventosDoMes = contexto.Fluxos
                .Where(f => f.Mes.Equals(mesAtual))
                .OrderBy(f => f.DataOcorrencia)
                .ThenBy(f => f.Tipo) // Receita (1) antes de Despesa (2)
                .ThenBy(f => f.Origem)
                .ThenBy(f => f.Descricao)
                .ToList();

            var saldoInicial = saldo;
            var totalReceitas = 0m;
            var totalDespesas = 0m;
            var menorSaldo = saldoInicial;
            var eventosProjetados = new List<EventoProjetado>(eventosDoMes.Count);

            foreach (var fluxo in eventosDoMes)
            {
                if (fluxo.Tipo == TipoFluxoCaixa.Receita)
                {
                    saldo += fluxo.Valor;
                    totalReceitas += fluxo.Valor;
                }
                else
                {
                    saldo -= fluxo.Valor;
                    totalDespesas += fluxo.Valor;
                }

                if (saldo < menorSaldo)
                    menorSaldo = saldo;

                eventosProjetados.Add(new EventoProjetado(
                    fluxo.DataOcorrencia,
                    fluxo.Descricao,
                    fluxo.Tipo,
                    fluxo.Valor,
                    fluxo.Origem,
                    fluxo.Simulado,
                    saldo));
            }

            var saldoFinal = saldo;
            var sobra = totalReceitas - totalDespesas;
            var abaixoMinimo = menorSaldo < contexto.SaldoMinimoDesejado;
            var precisariaReserva = menorSaldo < 0;

            meses.Add(new MesProjecao(
                mesAtual,
                saldoInicial,
                totalReceitas,
                totalDespesas,
                saldoFinal,
                sobra,
                menorSaldo,
                ClassificarSaldo(menorSaldo, contexto.SaldoMinimoDesejado),
                abaixoMinimo,
                precisariaReserva,
                eventosProjetados));

            mesAtual = mesAtual.Proximo();
        }

        var menor = meses.MinBy(m => m.MenorSaldo)!;
        var maiorSobra = meses.MaxBy(m => m.SobraDoMes)!;

        return new ProjecaoFinanceira(
            meses,
            contexto.SaldoDisponivelInicial,
            meses[^1].SaldoFinal,
            menor.MenorSaldo,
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
            || (simulada.MenorSaldo < atual.MenorSaldo && simulada.MenorSaldo < contextoAtual.SaldoMinimoDesejado);

        // Alerta de possível necessidade de reserva (§12): conta negativa projetada.
        // Não auto-utiliza a reserva — só sinaliza. Considera novos meses negativos
        // ou piora do menor saldo quando já há déficit.
        var precisariaReserva =
            simulada.MesesPrecisariaUsarReserva.Count > 0
            && (simulada.MesesPrecisariaUsarReserva.Count > atual.MesesPrecisariaUsarReserva.Count
                || simulada.MenorSaldo < atual.MenorSaldo);

        return new ComparacaoProjecao(
            atual,
            simulada,
            simulada.MenorSaldo - atual.MenorSaldo,
            simulada.SaldoFinal - atual.SaldoFinal,
            afetaMinimo,
            precisariaReserva);
    }

    private static ClassificacaoSaldo ClassificarSaldo(decimal saldoReferencia, decimal saldoMinimo)
    {
        if (saldoReferencia < saldoMinimo)
            return ClassificacaoSaldo.AbaixoReservaMinima;

        if (saldoReferencia < saldoMinimo * 1.5m)
            return ClassificacaoSaldo.Apertado;

        if (saldoReferencia < saldoMinimo * 3m)
            return ClassificacaoSaldo.Saudavel;

        return ClassificacaoSaldo.SobraAlta;
    }
}
