using Financeiro.Application.DTOs.Perfil;
using Financeiro.Application.Exceptions;
using Financeiro.Application.Interfaces;
using Financeiro.Domain.Entities;
using Financeiro.Domain.Enums;
using Financeiro.Domain.Repositories;

namespace Financeiro.Application.Services;

public class PerfilFinanceiroService : IPerfilFinanceiroService
{
    private readonly IPerfilFinanceiroRepository _perfilRepository;
    private readonly IMovimentacaoReservaRepository _movimentacaoRepository;
    private readonly ICurrentUserService _currentUser;

    public PerfilFinanceiroService(
        IPerfilFinanceiroRepository perfilRepository,
        IMovimentacaoReservaRepository movimentacaoRepository,
        ICurrentUserService currentUser)
    {
        _perfilRepository = perfilRepository;
        _movimentacaoRepository = movimentacaoRepository;
        _currentUser = currentUser;
    }

    public async Task<PerfilFinanceiroResponse> ObterAsync(CancellationToken cancellationToken = default)
    {
        var perfil = await ObterPerfilAsync(cancellationToken);
        return Map(perfil);
    }

    public async Task<PerfilFinanceiroResponse> AtualizarAsync(AtualizarPerfilRequest request, CancellationToken cancellationToken = default)
    {
        var perfil = await ObterPerfilAsync(cancellationToken);

        if (request.SaldoDisponivel.HasValue)
            perfil.AtualizarSaldo(request.SaldoDisponivel.Value);

        if (request.SaldoMinimoDesejado.HasValue)
            perfil.AtualizarSaldoMinimoDesejado(request.SaldoMinimoDesejado.Value);

        if (request.ReservaMeta.HasValue)
            perfil.AtualizarMetaReserva(request.ReservaMeta);

        await _perfilRepository.SalvarAlteracoesAsync(cancellationToken);
        return Map(perfil);
    }

    public async Task<MovimentacaoReservaResponse> RegistrarMovimentacaoReservaAsync(
        RegistrarMovimentacaoReservaRequest request,
        CancellationToken cancellationToken = default)
    {
        var perfil = await ObterPerfilAsync(cancellationToken);

        if (!Enum.TryParse<TipoMovimentacaoReserva>(request.Tipo, true, out var tipo))
            throw new Exceptions.ApplicationException("Tipo de movimentação inválido. Use Aporte ou Retirada.");

        var movimentacao = MovimentacaoReserva.Criar(_currentUser.UsuarioId, tipo, request.Valor, request.Data, request.Descricao);
        await _movimentacaoRepository.AdicionarAsync(movimentacao, cancellationToken);

        var novoValor = tipo == TipoMovimentacaoReserva.Aporte
            ? perfil.Reserva.ValorAtual + request.Valor
            : perfil.Reserva.ValorAtual - request.Valor;

        if (novoValor < 0)
            throw new Exceptions.ApplicationException("Saldo da reserva insuficiente para retirada.");

        perfil.Reserva.AtualizarValor(novoValor);
        await _movimentacaoRepository.SalvarAlteracoesAsync(cancellationToken);

        return new MovimentacaoReservaResponse(movimentacao.Id, tipo.ToString(), movimentacao.Valor, movimentacao.Data, movimentacao.Descricao);
    }

    public async Task<IReadOnlyList<MovimentacaoReservaResponse>> ListarMovimentacoesReservaAsync(CancellationToken cancellationToken = default)
    {
        var movimentacoes = await _movimentacaoRepository.ListarPorUsuarioAsync(_currentUser.UsuarioId, cancellationToken);
        return movimentacoes
            .Select(m => new MovimentacaoReservaResponse(m.Id, m.Tipo.ToString(), m.Valor, m.Data, m.Descricao))
            .ToList();
    }

    private async Task<PerfilFinanceiro> ObterPerfilAsync(CancellationToken cancellationToken)
    {
        return await _perfilRepository.ObterPorUsuarioAsync(_currentUser.UsuarioId, cancellationToken)
            ?? throw new NotFoundException("Perfil financeiro não encontrado.");
    }

    private static PerfilFinanceiroResponse Map(PerfilFinanceiro perfil) =>
        new(
            perfil.SaldoDisponivel,
            perfil.SaldoMinimoDesejado,
            perfil.DataAtualizacaoSaldo,
            new ReservaResponse(perfil.Reserva.ValorAtual, perfil.Reserva.Meta, perfil.Reserva.ProgressoMetaPercentual),
            perfil.SaldoDisponivel + perfil.Reserva.ValorAtual);
}
