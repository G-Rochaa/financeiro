using Financeiro.Application.DTOs.Projecao;
using Financeiro.Application.Interfaces;
using Financeiro.Application.Mappings;
using Financeiro.Domain;
using Financeiro.Domain.Projecao;
using Financeiro.Domain.ValueObjects;

namespace Financeiro.Application.Services;

public class SimulacaoService : ISimulacaoService
{
    private const int MesesPadrao = 12;

    private readonly IProjecaoContextBuilder _contextBuilder;
    private readonly IMotorProjecaoFinanceira _motor;
    private readonly ICurrentUserService _currentUser;
    private readonly IRelogio _relogio;

    public SimulacaoService(
        IProjecaoContextBuilder contextBuilder,
        IMotorProjecaoFinanceira motor,
        ICurrentUserService currentUser,
        IRelogio relogio)
    {
        _contextBuilder = contextBuilder;
        _motor = motor;
        _currentUser = currentUser;
        _relogio = relogio;
    }

    public async Task<ComparacaoProjecaoResponse> SimularCompraAsync(SimularCompraRequest request, CancellationToken cancellationToken = default)
    {
        var hoje = _relogio.Hoje();
        var mesInicial = MesReferencia.FromDate(hoje);
        var fluxosSimulados = ExpansorFluxosCaixa.ExpandirParcelamentoSimulado(
            request.Descricao,
            request.ValorTotal,
            request.NumeroParcelas,
            request.DataCompra,
            request.DiaVencimentoParcela,
            mesInicial,
            MesesPadrao,
            hoje,
            request.DataPrimeiraParcela);

        var montagem = await _contextBuilder.MontarAsync(
            _currentUser.UsuarioId,
            hoje,
            mesInicial,
            MesesPadrao,
            null,
            cancellationToken);

        var contextoAtual = montagem.Contexto;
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
}
