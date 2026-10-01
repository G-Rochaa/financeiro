using Financeiro.Application.DTOs.Perfil;
using Financeiro.Application.Exceptions;
using Financeiro.Application.Interfaces;
using Financeiro.Domain;
using Financeiro.Domain.Entities;
using Financeiro.Domain.Enums;
using Financeiro.Domain.Repositories;

namespace Financeiro.Application.Services;

public class PerfilFinanceiroService : IPerfilFinanceiroService
{
    private readonly IPerfilFinanceiroRepository _perfilRepository;
    private readonly IMovimentacaoReservaRepository _movimentacaoRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUsuarioAtualService _usuarioAtual;
    private readonly IRelogio _relogio;

    public PerfilFinanceiroService(
        IPerfilFinanceiroRepository perfilRepository,
        IMovimentacaoReservaRepository movimentacaoRepository,
        IUnitOfWork unitOfWork,
        IUsuarioAtualService usuarioAtual,
        IRelogio relogio)
    {
        _perfilRepository = perfilRepository;
        _movimentacaoRepository = movimentacaoRepository;
        _unitOfWork = unitOfWork;
        _usuarioAtual = usuarioAtual;
        _relogio = relogio;
    }

    public async Task<PerfilFinanceiroResposta> ObterAsync(CancellationToken cancellationToken = default)
    {
        var perfil = await ObterPerfilAsync(cancellationToken);
        return Mapear(perfil);
    }

    public async Task<PerfilFinanceiroResposta> AtualizarAsync(AtualizarPerfilRequisicao request, CancellationToken cancellationToken = default)
    {
        var perfil = await ObterPerfilAsync(cancellationToken);
        var utcAgora = _relogio.UtcAgora.UtcDateTime;

        if (request.SaldoDisponivel.HasValue)
            perfil.AtualizarSaldo(request.SaldoDisponivel.Value, utcAgora);

        if (request.SaldoMinimoDesejado.HasValue)
            perfil.AtualizarSaldoMinimoDesejado(request.SaldoMinimoDesejado.Value);

        if (request.ReservaMeta.HasValue)
            perfil.AtualizarMetaReserva(request.ReservaMeta);

        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
        return Mapear(perfil);
    }

    public async Task<MovimentacaoReservaResposta> RegistrarMovimentacaoReservaAsync(
        RegistrarMovimentacaoReservaRequisicao request,
        CancellationToken cancellationToken = default)
    {
        var perfil = await ObterPerfilAsync(cancellationToken);
        var tipo = request.Tipo;
        var utcAgora = _relogio.UtcAgora.UtcDateTime;

        switch (tipo)
        {
            case TipoMovimentacaoReserva.Aporte:
                perfil.Aportar(request.Valor, utcAgora);
                break;
            case TipoMovimentacaoReserva.Retirada:
                perfil.Retirar(request.Valor, utcAgora);
                break;
            default:
                throw new AplicacaoException("Tipo de movimentação inválido. Use Aporte ou Retirada.");
        }

        // Perfil + movimentação no mesmo SaveChanges (transferência atômica).
        var movimentacao = MovimentacaoReserva.Criar(_usuarioAtual.UsuarioId, tipo, request.Valor, request.Data, request.Descricao);
        await _movimentacaoRepository.AdicionarAsync(movimentacao, cancellationToken);
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);

        return new MovimentacaoReservaResposta(movimentacao.Id, tipo, movimentacao.Valor, movimentacao.Data, movimentacao.Descricao);
    }

    public async Task<IReadOnlyList<MovimentacaoReservaResposta>> ListarMovimentacoesReservaAsync(CancellationToken cancellationToken = default)
    {
        var movimentacoes = await _movimentacaoRepository.ListarPorUsuarioAsync(_usuarioAtual.UsuarioId, cancellationToken);
        return movimentacoes
            .Select(m => new MovimentacaoReservaResposta(m.Id, m.Tipo, m.Valor, m.Data, m.Descricao))
            .ToList();
    }

    private async Task<PerfilFinanceiro> ObterPerfilAsync(CancellationToken cancellationToken)
    {
        return await _perfilRepository.ObterPorUsuarioAsync(_usuarioAtual.UsuarioId, cancellationToken)
            ?? throw new NotFoundException("Perfil financeiro não encontrado.");
    }

    private static PerfilFinanceiroResposta Mapear(PerfilFinanceiro perfil) =>
        new(
            perfil.SaldoDisponivel,
            perfil.SaldoMinimoDesejado,
            perfil.DataAtualizacaoSaldo,
            new ReservaResposta(perfil.Reserva.ValorAtual, perfil.Reserva.Meta, perfil.Reserva.ProgressoMetaPercentual),
            perfil.SaldoDisponivel + perfil.Reserva.ValorAtual);
}
