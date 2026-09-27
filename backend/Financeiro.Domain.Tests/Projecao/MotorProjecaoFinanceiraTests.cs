using Financeiro.Domain.Enums;
using Financeiro.Domain.Projecao;
using Financeiro.Domain.ValueObjects;

namespace Financeiro.Domain.Tests.Projecao;

public class MotorProjecaoFinanceiraTests
{
    private readonly MotorProjecaoFinanceira _motor = new();

    [Fact]
    public void Projetar_ComecaDoSaldoManual_EAgregaMesComMenorSaldo()
    {
        // Regra §6: saldo atual manual + eventos ordenados cronologicamente.
        var mes = new MesReferencia(2026, 10);
        var fluxos = new List<FluxoCaixa>
        {
            new(TipoFluxoCaixa.Receita, 5000m, mes, new DateOnly(2026, 10, 5), "Salário", "ReceitaRecorrente"),
            new(TipoFluxoCaixa.Despesa, 1500m, mes, new DateOnly(2026, 10, 10), "Aluguel", "DespesaRecorrente"),
            new(TipoFluxoCaixa.Despesa, 200m, mes, new DateOnly(2026, 10, 15), "TV 1/10", "Parcela"),
            new(TipoFluxoCaixa.Despesa, 100m, mes, new DateOnly(2026, 10, 20), "Mercado", "Despesa"),
        };

        var contexto = new ContextoProjecao(
            SaldoDisponivelInicial: 7500m,
            ReservaAtual: 10000m,
            SaldoMinimoDesejado: 2000m,
            MesInicial: mes,
            QuantidadeMeses: 1,
            Fluxos: fluxos);

        var projecao = _motor.Projetar(contexto);

        Assert.Equal(7500m, projecao.SaldoInicial);
        Assert.Equal(10700m, projecao.SaldoFinal);
        // Menor saldo do mês inclui o saldo de abertura (antes dos eventos).
        Assert.Equal(7500m, projecao.MenorSaldo);
        Assert.Empty(projecao.MesesPrecisariaUsarReserva);

        var outubro = Assert.Single(projecao.Meses);
        Assert.Equal(7500m, outubro.SaldoInicial);
        Assert.Equal(5000m, outubro.TotalReceitas);
        Assert.Equal(1800m, outubro.TotalDespesas);
        Assert.Equal(10700m, outubro.SaldoFinal);
        Assert.Equal(7500m, outubro.MenorSaldo);
        Assert.False(outubro.PrecisariaUsarReserva);

        // Reserva não entra no saldo projetado da conta (§12).
        Assert.Equal(10000m, projecao.ReservaAtual);
    }

    [Fact]
    public void Projetar_SaldoNegativo_AlertaPossivelUsoDaReserva_SemAlterarReserva()
    {
        var mes = new MesReferencia(2026, 10);
        var fluxos = new List<FluxoCaixa>
        {
            new(TipoFluxoCaixa.Despesa, 3500m, mes, new DateOnly(2026, 10, 10), "Aluguel", "DespesaRecorrente"),
        };

        var contexto = new ContextoProjecao(
            SaldoDisponivelInicial: 3000m,
            ReservaAtual: 10000m,
            SaldoMinimoDesejado: 500m,
            MesInicial: mes,
            QuantidadeMeses: 1,
            Fluxos: fluxos);

        var projecao = _motor.Projetar(contexto);

        Assert.Equal(-500m, projecao.SaldoFinal);
        Assert.Equal(-500m, projecao.MenorSaldo);
        Assert.Contains(mes, projecao.MesesPrecisariaUsarReserva);
        Assert.True(Assert.Single(projecao.Meses).PrecisariaUsarReserva);
        // Motor não debita a reserva automaticamente.
        Assert.Equal(10000m, projecao.ReservaAtual);
    }

    [Fact]
    public void Comparar_CompraQuePioraDeficit_MarcaPrecisariaUsarReserva()
    {
        var mes = new MesReferencia(2026, 10);
        var baseFluxos = new List<FluxoCaixa>
        {
            new(TipoFluxoCaixa.Despesa, 4000m, mes, new DateOnly(2026, 10, 5), "Custo", "Despesa"),
        };
        var extras = new List<FluxoCaixa>
        {
            new(TipoFluxoCaixa.Despesa, 2000m, mes, new DateOnly(2026, 10, 15), "TV", "Simulacao", Simulado: true),
        };

        var atual = new ContextoProjecao(3000m, 8000m, 500m, mes, 1, baseFluxos);
        var simulado = new ContextoProjecao(3000m, 8000m, 500m, mes, 1, baseFluxos.Concat(extras).ToList());

        var comparacao = _motor.Comparar(atual, simulado);

        Assert.True(comparacao.ProjecaoAtual.MenorSaldo < 0);
        Assert.True(comparacao.ProjecaoComSimulacao.MenorSaldo < comparacao.ProjecaoAtual.MenorSaldo);
        Assert.True(comparacao.CompraPrecisariaUsarReserva);
        Assert.Equal(-2000m, comparacao.ImpactoMenorSaldo);
    }

    [Fact]
    public void Projetar_CarregaSaldoFinalParaProximoMes()
    {
        var out26 = new MesReferencia(2026, 10);
        var nov26 = new MesReferencia(2026, 11);
        var fluxos = new List<FluxoCaixa>
        {
            new(TipoFluxoCaixa.Receita, 1000m, out26, new DateOnly(2026, 10, 5), "Bonus", "Receita"),
            new(TipoFluxoCaixa.Despesa, 200m, nov26, new DateOnly(2026, 11, 1), "Assinatura", "DespesaRecorrente"),
        };

        var contexto = new ContextoProjecao(500m, 0m, 0m, out26, 2, fluxos);
        var projecao = _motor.Projetar(contexto);

        Assert.Equal(1500m, projecao.Meses[0].SaldoFinal);
        Assert.Equal(1500m, projecao.Meses[1].SaldoInicial);
        Assert.Equal(1300m, projecao.Meses[1].SaldoFinal);
    }
}
