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
    private readonly ICurrentUserService _currentUser;
    private readonly IRelogio _relogio;

    public ProjecaoService(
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

    public async Task<ProjecaoResponse> ObterProjecaoAsync(int meses = MesesPadrao, CancellationToken cancellationToken = default)
    {
        var hoje = _relogio.Hoje();
        var montagem = await _contextBuilder.MontarAsync(
            _currentUser.UsuarioId,
            hoje,
            MesReferencia.FromDate(hoje),
            meses,
            null,
            cancellationToken);

        return ProjecaoMapper.ToResponse(_motor.Projetar(montagem.Contexto));
    }
}
