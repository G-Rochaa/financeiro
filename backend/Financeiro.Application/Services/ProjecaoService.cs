using Financeiro.Application.DTOs.Projecao;
using Financeiro.Application.Interfaces;
using Financeiro.Application.Mappings;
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
        var hoje = DateOnly.FromDateTime(DateTime.UtcNow);
        var mesAtual = MesReferencia.FromDate(hoje);

        var perfil = await _perfilRepository.ObterPorUsuarioAsync(usuarioId, cancellationToken)
            ?? throw new Exceptions.NotFoundException("Perfil financeiro não encontrado.");

        var receitasRecorrentes = await _receitaRecorrenteRepository.ListarAtivasAsync(usuarioId, cancellationToken);
        var despesasRecorrentes = await _despesaRecorrenteRepository.ListarAtivasAsync(usuarioId, cancellationToken);
        var parcelas = await _parcelamentoRepository.ListarParcelasAtivasFuturasAsync(usuarioId, hoje, cancellationToken);
        var receitasMes = await _receitaRepository.ListarAtivasFuturasAsync(usuarioId, mesAtual.PrimeiroDia(), cancellationToken);
        var despesasMes = await _despesaRepository.ListarAtivasFuturasAsync(usuarioId, mesAtual.PrimeiroDia(), cancellationToken);

        var rendaMensal = receitasRecorrentes.Sum(r => r.Valor);
        var gastosFixos = despesasRecorrentes.Sum(d => d.Valor);
        var parcelasDoMes = parcelas.Where(p => MesReferencia.FromDate(p.DataVencimento).Equals(mesAtual)).Sum(p => p.Valor);

        var receitasVariaveisMes = receitasMes
            .Where(r => r.DataPrevista.Month == mesAtual.Mes && r.DataPrevista.Year == mesAtual.Ano)
            .Sum(r => r.Valor);

        var despesasVariaveisMes = despesasMes
            .Where(d => d.DataPrevista.Month == mesAtual.Mes && d.DataPrevista.Year == mesAtual.Ano)
            .Sum(d => d.Valor);

        var fluxo = new FluxoMesResponse(
            rendaMensal + receitasVariaveisMes,
            gastosFixos,
            despesasVariaveisMes,
            parcelasDoMes,
            rendaMensal + receitasVariaveisMes - gastosFixos - despesasVariaveisMes - parcelasDoMes);

        var projecao = await ObterProjecaoAsync(MesesPadrao, cancellationToken);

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
            despesasRecorrentes.Count,
            parcelamentosAtivos,
            itensAtrasados,
            projecao,
            fluxo,
            new ReservaDashboardResponse(
                perfil.Reserva.ValorAtual,
                perfil.Reserva.Meta,
                perfil.Reserva.ProgressoMetaPercentual,
                perfil.SaldoMinimoDesejado));
    }

    public async Task<ComparacaoProjecaoResponse> SimularCompraAsync(SimularCompraRequest request, CancellationToken cancellationToken = default)
    {
        var hoje = DateOnly.FromDateTime(DateTime.UtcNow);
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
        var hoje = DateOnly.FromDateTime(DateTime.UtcNow);
        return await _contextBuilder.ConstruirAsync(
            _currentUser.UsuarioId,
            hoje,
            MesReferencia.FromDate(hoje),
            meses,
            null,
            cancellationToken);
    }
}
