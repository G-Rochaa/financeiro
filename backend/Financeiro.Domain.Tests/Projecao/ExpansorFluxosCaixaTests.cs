using Financeiro.Domain.Entities;
using Financeiro.Domain.Enums;
using Financeiro.Domain.Projecao;
using Financeiro.Domain.ValueObjects;

namespace Financeiro.Domain.Tests.Projecao;

public class ExpansorFluxosCaixaTests
{
    [Fact]
    public void Expandir_IgnoraEventosAnterioresAHoje_InclusiveRecorrentesDoMes()
    {
        // Regra §9: se hoje é dia 22, recorrente no dia 5 não entra de novo neste mês.
        var hoje = new DateOnly(2026, 10, 22);
        var mes = MesReferencia.FromDate(hoje);

        var receitaAvulsaPassada = Receita.Criar(Guid.NewGuid(), "Extra", 100m, new DateOnly(2026, 10, 10));
        var receitaAvulsaFutura = Receita.Criar(Guid.NewGuid(), "Freelance", 300m, new DateOnly(2026, 10, 25));
        var salario = ReceitaRecorrente.Criar(Guid.NewGuid(), "Salário", 5000m, 5, new DateOnly(2026, 1, 1));
        var aluguel = DespesaRecorrente.Criar(Guid.NewGuid(), "Aluguel", 1500m, 10, new DateOnly(2026, 1, 1));

        var fluxos = ExpansorFluxosCaixa.Expandir(
            hoje,
            mes,
            quantidadeMeses: 2,
            [receitaAvulsaPassada, receitaAvulsaFutura],
            [salario],
            [],
            [aluguel],
            []);

        Assert.DoesNotContain(fluxos, f => f.Descricao == "Extra");
        Assert.Contains(fluxos, f => f.Descricao == "Freelance" && f.DataOcorrencia == new DateOnly(2026, 10, 25));

        // Outubro: salário dia 5 e aluguel dia 10 já passaram — só novembro.
        Assert.DoesNotContain(fluxos, f => f.Descricao == "Salário" && f.Mes.Equals(mes));
        Assert.DoesNotContain(fluxos, f => f.Descricao == "Aluguel" && f.Mes.Equals(mes));
        Assert.Contains(fluxos, f => f.Descricao == "Salário" && f.DataOcorrencia == new DateOnly(2026, 11, 5));
        Assert.Contains(fluxos, f => f.Descricao == "Aluguel" && f.DataOcorrencia == new DateOnly(2026, 11, 10));
    }

    [Fact]
    public void ExpandirParcelamentoSimulado_NaoIncluiParcelasAntesDaDataReferencia()
    {
        var hoje = new DateOnly(2026, 10, 20);
        var mes = MesReferencia.FromDate(hoje);

        // Compra "este mês" com vencimento dia 10 → primeira parcela já passou.
        var fluxos = ExpansorFluxosCaixa.ExpandirParcelamentoSimulado(
            "Notebook",
            2000m,
            2,
            dataCompra: new DateOnly(2026, 10, 5),
            diaVencimentoParcela: 10,
            mes,
            quantidadeMeses: 3,
            dataReferencia: hoje);

        Assert.DoesNotContain(fluxos, f => f.DataOcorrencia < hoje);
        Assert.All(fluxos, f => Assert.True(f.Simulado));
        Assert.Contains(fluxos, f => f.DataOcorrencia == new DateOnly(2026, 11, 10));
    }
}
