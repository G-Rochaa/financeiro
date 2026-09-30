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
            [],
            []);

        Assert.DoesNotContain(fluxos, f => f.Descricao == "Extra");
        Assert.Contains(fluxos, f => f.Descricao == "Freelance" && f.DataOcorrencia == new DateOnly(2026, 10, 25));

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

    [Fact]
    public void Expandir_AporteRecorrente_GeraFluxosDeSaidaNaProjecao()
    {
        var hoje = new DateOnly(2026, 10, 1);
        var mes = MesReferencia.FromDate(hoje);

        var aporteRecorrente = AporteRecorrente.Criar(
            Guid.NewGuid(),
            "Aporte mensal reserva",
            1000m,
            diaReferencia: 15,
            dataInicio: new DateOnly(2026, 10, 1));

        var fluxos = ExpansorFluxosCaixa.Expandir(
            hoje,
            mes,
            quantidadeMeses: 3,
            [],
            [],
            [],
            [],
            [],
            [aporteRecorrente]);

        var fluxosAporte = fluxos.Where(f => f.Origem == "AporteRecorrente").ToList();
        Assert.Equal(3, fluxosAporte.Count);
        Assert.All(fluxosAporte, f => Assert.Equal(TipoFluxoCaixa.Despesa, f.Tipo));
        Assert.All(fluxosAporte, f => Assert.Equal(1000m, f.Valor));
        Assert.Contains(fluxosAporte, f => f.DataOcorrencia == new DateOnly(2026, 10, 15));
        Assert.Contains(fluxosAporte, f => f.DataOcorrencia == new DateOnly(2026, 11, 15));
        Assert.Contains(fluxosAporte, f => f.DataOcorrencia == new DateOnly(2026, 12, 15));
    }

    [Fact]
    public void Expandir_AporteRecorrente_ClampDiaEmMesesCurtos()
    {
        var hoje = new DateOnly(2026, 1, 1);
        var mes = MesReferencia.FromDate(hoje);

        var aporteRecorrente = AporteRecorrente.Criar(
            Guid.NewGuid(),
            "Aporte fim de mês",
            500m,
            diaReferencia: 28,
            dataInicio: new DateOnly(2026, 1, 1));

        var fluxos = ExpansorFluxosCaixa.Expandir(
            hoje,
            mes,
            quantidadeMeses: 3,
            [],
            [],
            [],
            [],
            [],
            [aporteRecorrente]);

        var fluxosAporte = fluxos.Where(f => f.Origem == "AporteRecorrente").ToList();
        Assert.Equal(3, fluxosAporte.Count);
        Assert.Contains(fluxosAporte, f => f.DataOcorrencia == new DateOnly(2026, 1, 28));
        Assert.Contains(fluxosAporte, f => f.DataOcorrencia == new DateOnly(2026, 2, 28));
        Assert.Contains(fluxosAporte, f => f.DataOcorrencia == new DateOnly(2026, 3, 28));
    }

    [Fact]
    public void Expandir_AporteRecorrente_IgnoraInativo()
    {
        var hoje = new DateOnly(2026, 10, 1);
        var mes = MesReferencia.FromDate(hoje);

        var aporteRecorrente = AporteRecorrente.Criar(
            Guid.NewGuid(),
            "Aporte inativo",
            1000m,
            diaReferencia: 15,
            dataInicio: new DateOnly(2026, 10, 1));

        aporteRecorrente.Desativar();

        var fluxos = ExpansorFluxosCaixa.Expandir(
            hoje,
            mes,
            quantidadeMeses: 3,
            [],
            [],
            [],
            [],
            [],
            [aporteRecorrente]);

        var fluxosAporte = fluxos.Where(f => f.Origem == "AporteRecorrente").ToList();
        Assert.Empty(fluxosAporte);
    }

    [Fact]
    public void Expandir_AporteRecorrente_RespeitaDataFim()
    {
        var hoje = new DateOnly(2026, 10, 1);
        var mes = MesReferencia.FromDate(hoje);

        var aporteRecorrente = AporteRecorrente.Criar(
            Guid.NewGuid(),
            "Aporte temporário",
            500m,
            diaReferencia: 15,
            dataInicio: new DateOnly(2026, 10, 1),
            dataFim: new DateOnly(2026, 11, 30));

        var fluxos = ExpansorFluxosCaixa.Expandir(
            hoje,
            mes,
            quantidadeMeses: 4,
            [],
            [],
            [],
            [],
            [],
            [aporteRecorrente]);

        var fluxosAporte = fluxos.Where(f => f.Origem == "AporteRecorrente").ToList();
        Assert.Equal(2, fluxosAporte.Count);
        Assert.Contains(fluxosAporte, f => f.DataOcorrencia == new DateOnly(2026, 10, 15));
        Assert.Contains(fluxosAporte, f => f.DataOcorrencia == new DateOnly(2026, 11, 15));
        Assert.DoesNotContain(fluxosAporte, f => f.DataOcorrencia >= new DateOnly(2026, 12, 1));
    }
}
