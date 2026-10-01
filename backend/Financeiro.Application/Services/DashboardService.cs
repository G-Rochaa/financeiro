using Financeiro.Application.DTOs.Projecao;
using Financeiro.Application.Interfaces;
using Financeiro.Application.Mappings;
using Financeiro.Domain;
using Financeiro.Domain.Enums;
using Financeiro.Domain.Projecao;
using Financeiro.Domain.Repositories;
using Financeiro.Domain.ValueObjects;

namespace Financeiro.Application.Services;

public class DashboardService : IDashboardService
{
    private const int MesesPadrao = 12;

    private readonly IProjecaoContextBuilder _contextBuilder;
    private readonly IMotorProjecaoFinanceira _motor;
    private readonly IReceitaRepository _receitaRepository;
    private readonly IDespesaRepository _despesaRepository;
    private readonly IUsuarioAtualService _usuarioAtual;
    private readonly IRelogio _relogio;

    public DashboardService(
        IProjecaoContextBuilder contextBuilder,
        IMotorProjecaoFinanceira motor,
        IReceitaRepository receitaRepository,
        IDespesaRepository despesaRepository,
        IUsuarioAtualService usuarioAtual,
        IRelogio relogio)
    {
        _contextBuilder = contextBuilder;
        _motor = motor;
        _receitaRepository = receitaRepository;
        _despesaRepository = despesaRepository;
        _usuarioAtual = usuarioAtual;
        _relogio = relogio;
    }

    public async Task<DashboardResposta> ObterDashboardAsync(CancellationToken cancellationToken = default)
    {
        var usuarioId = _usuarioAtual.UsuarioId;
        var hoje = _relogio.Hoje();

        // Uma única montagem: perfil, recorrências, parcelamentos e fluxos (sem consultas duplicadas).
        var montagem = await _contextBuilder.MontarAsync(
            usuarioId,
            hoje,
            MesReferencia.FromDate(hoje),
            MesesPadrao,
            null,
            cancellationToken);

        var perfil = montagem.Perfil;
        var receitasVigentes = montagem.ReceitasRecorrentes.Where(r => r.VigenteEm(hoje)).ToList();
        var despesasVigentes = montagem.DespesasRecorrentes.Where(d => d.VigenteEm(hoje)).ToList();

        var rendaMensal = receitasVigentes.Sum(r => r.Valor);
        var gastosFixos = despesasVigentes.Sum(d => d.Valor);

        var projecaoDominio = _motor.Projetar(montagem.Contexto);
        var projecao = MapeadorProjecao.MapearParaResposta(projecaoDominio);
        var eventosMes = projecao.Meses.FirstOrDefault()?.Eventos ?? [];

        decimal SomarOrigem(params string[] origens) =>
            eventosMes.Where(e => origens.Contains(e.Origem)).Sum(e => e.Valor);

        var receitasMes = SomarOrigem(OrigensFluxo.Receita, OrigensFluxo.ReceitaRecorrente);
        var gastosFixosMes = SomarOrigem(OrigensFluxo.DespesaRecorrente);
        var despesasVariaveisMes = SomarOrigem(OrigensFluxo.Despesa);
        var parcelasDoMes = SomarOrigem(OrigensFluxo.Parcela);
        var aportesMes = SomarOrigem(OrigensFluxo.AporteRecorrente);

        var fluxo = new FluxoMesResposta(
            receitasMes,
            gastosFixosMes,
            despesasVariaveisMes,
            parcelasDoMes,
            aportesMes,
            receitasMes - gastosFixosMes - despesasVariaveisMes - parcelasDoMes);

        var itensAtrasados =
            await _receitaRepository.ContarAtrasadasAsync(usuarioId, hoje, cancellationToken) +
            await _despesaRepository.ContarAtrasadasAsync(usuarioId, hoje, cancellationToken);

        var parcelamentosAtivos = montagem.Parcelamentos.Count(p =>
            p.Parcelas.Any(pa => pa.Status == StatusItem.Ativa && pa.EhFutura(hoje)));

        return new DashboardResposta(
            rendaMensal,
            perfil.SaldoDisponivel,
            gastosFixos,
            parcelasDoMes,
            despesasVigentes.Count,
            parcelamentosAtivos,
            itensAtrasados,
            projecao,
            fluxo,
            new ReservaDashboardResposta(
                perfil.Reserva.ValorAtual,
                perfil.Reserva.Meta,
                perfil.Reserva.ProgressoMetaPercentual));
    }
}
