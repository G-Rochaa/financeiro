using Financeiro.Domain.Entities;
using Financeiro.Domain.Enums;
using Financeiro.Domain.ValueObjects;

namespace Financeiro.Domain.Projecao;

public static class ExpansorFluxosCaixa
{
    public static IReadOnlyList<FluxoCaixa> Expandir(
        DateOnly dataReferencia,
        MesReferencia mesInicial,
        int quantidadeMeses,
        IEnumerable<Receita> receitas,
        IEnumerable<ReceitaRecorrente> receitasRecorrentes,
        IEnumerable<Despesa> despesas,
        IEnumerable<DespesaRecorrente> despesasRecorrentes,
        IEnumerable<Parcelamento> parcelamentos,
        IEnumerable<AporteRecorrente> aportesRecorrentes,
        IEnumerable<FluxoCaixa>? fluxosExtras = null)
    {
        var fim = mesInicial;
        for (var i = 1; i < quantidadeMeses; i++)
            fim = fim.Proximo();

        var fluxos = new List<FluxoCaixa>();

        foreach (var receita in receitas)
        {
            if (receita.Status != StatusItem.Ativa || receita.DataPrevista < dataReferencia)
                continue;

            if (EstaNoPeriodo(MesReferencia.FromDate(receita.DataPrevista), mesInicial, fim))
            {
                fluxos.Add(new FluxoCaixa(
                    TipoFluxoCaixa.Receita,
                    receita.Valor,
                    MesReferencia.FromDate(receita.DataPrevista),
                    receita.DataPrevista,
                    receita.Descricao,
                    OrigensFluxo.Receita));
            }
        }

        foreach (var despesa in despesas)
        {
            if (despesa.Status != StatusItem.Ativa || despesa.DataPrevista < dataReferencia)
                continue;

            if (EstaNoPeriodo(MesReferencia.FromDate(despesa.DataPrevista), mesInicial, fim))
            {
                fluxos.Add(new FluxoCaixa(
                    TipoFluxoCaixa.Despesa,
                    despesa.Valor,
                    MesReferencia.FromDate(despesa.DataPrevista),
                    despesa.DataPrevista,
                    despesa.Descricao,
                    OrigensFluxo.Despesa));
            }
        }

        foreach (var recorrente in receitasRecorrentes.Where(r => r.Ativa))
        {
            fluxos.AddRange(ExpandirRecorrente(
                dataReferencia,
                mesInicial,
                fim,
                recorrente.Valor,
                recorrente.DiaReferencia,
                recorrente.DataInicio,
                recorrente.DataFim,
                recorrente.Descricao,
                TipoFluxoCaixa.Receita,
                OrigensFluxo.ReceitaRecorrente));
        }

        foreach (var recorrente in despesasRecorrentes.Where(r => r.Ativa))
        {
            fluxos.AddRange(ExpandirRecorrente(
                dataReferencia,
                mesInicial,
                fim,
                recorrente.Valor,
                recorrente.DiaReferencia,
                recorrente.DataInicio,
                recorrente.DataFim,
                recorrente.Descricao,
                TipoFluxoCaixa.Despesa,
                OrigensFluxo.DespesaRecorrente));
        }

        foreach (var aporte in aportesRecorrentes.Where(a => a.Ativa))
        {
            fluxos.AddRange(ExpandirRecorrente(
                dataReferencia,
                mesInicial,
                fim,
                aporte.Valor,
                aporte.DiaReferencia,
                aporte.DataInicio,
                aporte.DataFim,
                aporte.Descricao,
                TipoFluxoCaixa.Despesa,
                OrigensFluxo.AporteRecorrente));
        }

        foreach (var parcelamento in parcelamentos)
        {
            foreach (var parcela in parcelamento.Parcelas)
            {
                if (parcela.Status != StatusItem.Ativa || parcela.DataVencimento < dataReferencia)
                    continue;

                var mes = MesReferencia.FromDate(parcela.DataVencimento);
                if (!EstaNoPeriodo(mes, mesInicial, fim))
                    continue;

                var total = parcelamento.NumeroParcelas;
                var desc = total == 1
                    ? parcelamento.Descricao
                    : $"{parcelamento.Descricao} ({parcela.Numero}/{total})";

                fluxos.Add(new FluxoCaixa(
                    TipoFluxoCaixa.Despesa,
                    parcela.Valor,
                    mes,
                    parcela.DataVencimento,
                    desc,
                    OrigensFluxo.Parcela));
            }
        }

        if (fluxosExtras is not null)
            fluxos.AddRange(fluxosExtras);

        return fluxos;
    }

    public static IReadOnlyList<FluxoCaixa> ExpandirParcelamentoSimulado(
        string descricao,
        decimal valorTotal,
        int numeroParcelas,
        DateOnly dataCompra,
        int diaVencimentoParcela,
        MesReferencia mesInicial,
        int quantidadeMeses,
        DateOnly? dataReferencia = null,
        DateOnly? dataPrimeiraParcela = null)
    {
        var parcelamento = Parcelamento.Criar(
            Guid.Empty,
            descricao,
            valorTotal,
            numeroParcelas,
            dataCompra,
            diaVencimentoParcela,
            dataPrimeiraParcela);

        var fim = mesInicial;
        for (var i = 1; i < quantidadeMeses; i++)
            fim = fim.Proximo();

        // Eventos com data >= hoje (mesma regra dos parcelamentos reais).
        var corte = dataReferencia ?? dataCompra;

        return parcelamento.Parcelas
            .Where(p => p.Status == StatusItem.Ativa && p.DataVencimento >= corte)
            .Select(p => new FluxoCaixa(
                TipoFluxoCaixa.Despesa,
                p.Valor,
                MesReferencia.FromDate(p.DataVencimento),
                p.DataVencimento,
                numeroParcelas == 1
                    ? descricao
                    : $"{descricao} ({p.Numero}/{numeroParcelas})",
                OrigensFluxo.Simulacao,
                Simulado: true))
            .Where(f => EstaNoPeriodo(f.Mes, mesInicial, fim))
            .ToList();
    }

    private static IEnumerable<FluxoCaixa> ExpandirRecorrente(
        DateOnly dataReferencia,
        MesReferencia mesInicial,
        MesReferencia mesFinal,
        decimal valor,
        int diaReferencia,
        DateOnly dataInicio,
        DateOnly? dataFim,
        string descricao,
        TipoFluxoCaixa tipo,
        string origem)
    {
        var mesAtual = mesInicial;

        while (Compare(mesAtual, mesFinal) <= 0)
        {
            var dia = Math.Min(diaReferencia, DateTime.DaysInMonth(mesAtual.Ano, mesAtual.Mes));
            var dataOcorrencia = new DateOnly(mesAtual.Ano, mesAtual.Mes, dia);

            if (dataOcorrencia >= dataInicio &&
                dataOcorrencia >= dataReferencia &&
                (dataFim is null || dataOcorrencia <= dataFim))
            {
                yield return new FluxoCaixa(tipo, valor, mesAtual, dataOcorrencia, descricao, origem);
            }

            mesAtual = mesAtual.Proximo();
        }
    }

    private static bool EstaNoPeriodo(MesReferencia mes, MesReferencia inicio, MesReferencia fim) =>
        Compare(mes, inicio) >= 0 && Compare(mes, fim) <= 0;

    private static int Compare(MesReferencia a, MesReferencia b)
    {
        var cmp = a.Ano.CompareTo(b.Ano);
        return cmp != 0 ? cmp : a.Mes.CompareTo(b.Mes);
    }
}
