using Financeiro.Application.DTOs.Projecao;
using Financeiro.Application.Interfaces;
using Financeiro.Application.Mappings;
using Financeiro.Domain;
using Financeiro.Domain.Projecao;
using Financeiro.Domain.ValueObjects;

namespace Financeiro.Application.Services;

public class ProjecaoService : IProjecaoService
{
    private const int MesesPadrao = 12;

    private readonly IProjecaoContextBuilder _contextBuilder;
    private readonly IMotorProjecaoFinanceira _motor;
    private readonly IUsuarioAtualService _usuarioAtual;
    private readonly IRelogio _relogio;

    public ProjecaoService(
        IProjecaoContextBuilder contextBuilder,
        IMotorProjecaoFinanceira motor,
        IUsuarioAtualService usuarioAtual,
        IRelogio relogio)
    {
        _contextBuilder = contextBuilder;
        _motor = motor;
        _usuarioAtual = usuarioAtual;
        _relogio = relogio;
    }

    public async Task<ProjecaoResposta> ObterProjecaoAsync(int meses = MesesPadrao, CancellationToken cancellationToken = default)
    {
        var hoje = _relogio.Hoje();
        var montagem = await _contextBuilder.MontarAsync(
            _usuarioAtual.UsuarioId,
            hoje,
            MesReferencia.FromDate(hoje),
            meses,
            null,
            cancellationToken);

        return MapeadorProjecao.MapearParaResposta(_motor.Projetar(montagem.Contexto));
    }
}
