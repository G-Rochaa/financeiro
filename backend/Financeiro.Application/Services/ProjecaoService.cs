using Financeiro.Application.DTOs.Projecao;
using Financeiro.Application.Interfaces;
using Financeiro.Application.Mappings;
using Financeiro.Domain;
using Financeiro.Domain.Enums;
using Financeiro.Domain.Repositories;
using Financeiro.Domain.Projecao;
using Financeiro.Domain.ValueObjects;

namespace Financeiro.Application.Services;

public class ProjecaoService : IProjecaoService
{
    private const int MesesPadrao = 12;

    private readonly IProjecaoContextBuilder _contextBuilder;
    private readonly IMotorProjecaoFinanceira _motor;
    private readonly IPerfilFinanceiroRepository _perfilRepository;
    private readonly IReceitaRecorrenteRepository _receitaRecorrenteRepository;
    private readonly IDespesaRecorrenteRepository _despesaRecorrenteRepository;
    private readonly IParcelamentoRepository _parcelamentoRepository;
    private readonly IReceitaRepository _receitaRepository;
    private readonly IDespesaRepository _despesaRepository;
    private readonly ICurrentUserService _currentUser;

    public ProjecaoService(
        IProjecaoContextBuilder contextBuilder,
        IMotorProjecaoFinanceira motor,
        IPerfilFinanceiroRepository perfilRepository,
        IReceitaRecorrenteRepository receitaRecorrenteRepository,
        IDespesaRecorrenteRepository despesaRecorrenteRepository,
        IParcelamentoRepository parcelamentoRepository,
        IReceitaRepository receitaRepository,
        IDespesaRepository despesaRepository,
        ICurrentUserService currentUser)
    {
        _contextBuilder = contextBuilder;
        _motor = motor;
        _perfilRepository = perfilRepository;
        _receitaRecorrenteRepository = receitaRecorrenteRepository;
        _despesaRecorrenteRepository = despesaRecorrenteRepository;
        _parcelamentoRepository = parcelamentoRepository;
        _receitaRepository = receitaRepository;
        _despesaRepository = despesaRepository;
        _currentUser = currentUser;
    }

    public async Task<ProjecaoResponse> ObterProjecaoAsync(int meses = MesesPadrao, CancellationToken cancellationToken = default)
    {
        var contexto = await ConstruirContextoAsync(meses, cancellationToken);
        return ProjecaoMapper.ToResponse(_motor.Projetar(contexto));
    }

    public async Task<DashboardResponse> ObterDashboardAsync(CancellationToken cancellationToken = default)
    {
        var usuarioId = _currentUser.UsuarioId;
        var hoje = DataReferenciaProjecao.Hoje();

        var perfil = await _perfilRepository.ObterPorUsuarioAsync(usuarioId, cancellationToken)
            ?? throw new Exceptions.NotFoundException("Perfil financeiro não encontrado.");

        var receitasRecorrentes = await _receitaRecorrenteRepository.ListarAtivasAsync(usuarioId, cancellationToken);
        var despesasRecorrentes = await _despesaRecorrenteRepository.ListarAtivasAsync(usuarioId, cancellationToken);

        // Só recorrências vigentes hoje (respeita DataInicio/DataFim).
        var receitasVigentes = receitasRecorrentes.Where(r => r.VigenteEm(hoje)).ToList();
        var despesasVigentes = despesasRecorrentes.Where(d => d.VigenteEm(hoje)).ToList();

        var rendaMensal = receitasVigentes.Sum(r => r.Valor);
        var gastosFixos = despesasVigentes.Sum(d => d.Valor);

        // Fluxo do mês atual vem do mesmo motor da projeção: eventos a partir de hoje (regra §9 do doc).
        var projecao = await ObterProjecaoAsync(MesesPadrao, cancellationToken);
        var eventosMes = projecao.Meses.FirstOrDefault()?.Eventos ?? [];

        decimal SomarOrigem(params string[] origens) =>
            eventosMes.Where(e => origens.Contains(e.Origem)).Sum(e => e.Valor);

        var receitasMes = SomarOrigem(OrigensFluxo.Receita, OrigensFluxo.ReceitaRecorrente);
        var gastosFixosMes = SomarOrigem(OrigensFluxo.DespesaRecorrente);
        var despesasVariaveisMes = SomarOrigem(OrigensFluxo.Despesa);
        var parcelasDoMes = SomarOrigem(OrigensFluxo.Parcela);
        var aportesMes = SomarOrigem(OrigensFluxo.AporteRecorrente);

        var fluxo = new FluxoMesResponse(
            receitasMes,
            gastosFixosMes,
            despesasVariaveisMes,
            parcelasDoMes,
            aportesMes,
            receitasMes - gastosFixosMes - despesasVariaveisMes - parcelasDoMes);
        var itensAtrasados =
            await _receitaRepository.ContarAtrasadasAsync(usuarioId, hoje, cancellationToken) +
            await _despesaRepository.ContarAtrasadasAsync(usuarioId, hoje, cancellationToken);

        var parcelamentos = await _parcelamentoRepository.ListarPorUsuarioAsync(usuarioId, cancellationToken);
        var parcelamentosAtivos = parcelamentos.Count(p => p.Parcelas.Any(pa => pa.Status == StatusItem.Ativa && pa.EhFutura(hoje)));

        return new DashboardResponse(
            rendaMensal,
            perfil.SaldoDisponivel,
            gastosFixos,
            parcelasDoMes,
            despesasVigentes.Count,
            parcelamentosAtivos,
            itensAtrasados,
            projecao,
            fluxo,
            new ReservaDashboardResponse(
                perfil.Reserva.ValorAtual,
                perfil.Reserva.Meta,
                perfil.Reserva.ProgressoMetaPercentual));
    }

    public async Task<ComparacaoProjecaoResponse> SimularCompraAsync(SimularCompraRequest request, CancellationToken cancellationToken = default)
    {
        var hoje = DataReferenciaProjecao.Hoje();
        var mesInicial = MesReferencia.FromDate(hoje);
        var fluxosSimulados = ExpansorFluxosCaixa.ExpandirParcelamentoSimulado(
            request.Descricao,
            request.ValorTotal,
            request.NumeroParcelas,
            request.DataCompra,
            request.DiaVencimentoParcela,
            mesInicial,
            MesesPadrao,
            hoje);

        var contextoAtual = await ConstruirContextoAsync(MesesPadrao, cancellationToken);
        var contextoSimulado = new ContextoProjecao(
            contextoAtual.SaldoDisponivelInicial,
            contextoAtual.ReservaAtual,
            contextoAtual.SaldoMinimoDesejado,
            contextoAtual.MesInicial,
            contextoAtual.QuantidadeMeses,
            contextoAtual.Fluxos.Concat(fluxosSimulados).ToList());

        var comparacao = _motor.Comparar(contextoAtual, contextoSimulado);
        return ProjecaoMapper.ToResponse(comparacao);
    }

    private async Task<ContextoProjecao> ConstruirContextoAsync(int meses, CancellationToken cancellationToken)
    {
        var hoje = DataReferenciaProjecao.Hoje();
        return await _contextBuilder.ConstruirAsync(
            _currentUser.UsuarioId,
            hoje,
            MesReferencia.FromDate(hoje),
            meses,
            null,
            cancellationToken);
    }
}
