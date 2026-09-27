using Financeiro.Application.DTOs.Parcelamentos;
using Financeiro.Application.Exceptions;
using Financeiro.Application.Interfaces;
using Financeiro.Domain;
using Financeiro.Domain.Entities;
using Financeiro.Domain.Repositories;

namespace Financeiro.Application.Services;

public class ParcelamentoService : IParcelamentoService
{
    private readonly IParcelamentoRepository _repository;
    private readonly ICurrentUserService _currentUser;

    public ParcelamentoService(IParcelamentoRepository repository, ICurrentUserService currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<ParcelamentoResponse>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var parcelamentos = await _repository.ListarPorUsuarioAsync(_currentUser.UsuarioId, cancellationToken);
        return parcelamentos.Select(Map).ToList();
    }

    public async Task<ParcelamentoResponse> CriarAsync(CriarParcelamentoRequest request, CancellationToken cancellationToken = default)
    {
        var parcelamento = Parcelamento.Criar(
            _currentUser.UsuarioId,
            request.Descricao,
            request.ValorTotal,
            request.NumeroParcelas,
            request.DataCompra,
            request.DiaVencimentoParcela);

        await _repository.AdicionarAsync(parcelamento, cancellationToken);
        await _repository.SalvarAlteracoesAsync(cancellationToken);
        return Map(parcelamento);
    }

    public async Task PagarParcelaAsync(Guid parcelamentoId, int numeroParcela, CancellationToken cancellationToken = default)
    {
        var parcelamento = await ObterAsync(parcelamentoId, cancellationToken);
        var parcela = parcelamento.Parcelas.FirstOrDefault(p => p.Numero == numeroParcela)
            ?? throw new NotFoundException("Parcela não encontrada.");

        parcela.Concluir();
        await _repository.SalvarAlteracoesAsync(cancellationToken);
    }

    public async Task CancelarParcelasFuturasAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var parcelamento = await ObterAsync(id, cancellationToken);
        parcelamento.CancelarParcelasFuturas(DataReferenciaProjecao.Hoje());
        await _repository.SalvarAlteracoesAsync(cancellationToken);
    }

    private async Task<Parcelamento> ObterAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _repository.ObterPorIdAsync(id, _currentUser.UsuarioId, cancellationToken)
            ?? throw new NotFoundException("Parcelamento não encontrado.");
    }

    private static ParcelamentoResponse Map(Parcelamento parcelamento) =>
        new(
            parcelamento.Id,
            parcelamento.Descricao,
            parcelamento.ValorTotal,
            parcelamento.NumeroParcelas,
            parcelamento.DataCompra,
            parcelamento.DiaVencimentoParcela,
            parcelamento.Parcelas.Select(p => new ParcelaResponse(p.Numero, p.Valor, p.DataVencimento, p.Status.ToString())).ToList());
}
