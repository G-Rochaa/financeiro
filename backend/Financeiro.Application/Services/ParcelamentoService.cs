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
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUsuarioAtualService _usuarioAtual;
    private readonly IRelogio _relogio;

    public ParcelamentoService(
        IParcelamentoRepository repository,
        IUnitOfWork unitOfWork,
        IUsuarioAtualService usuarioAtual,
        IRelogio relogio)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _usuarioAtual = usuarioAtual;
        _relogio = relogio;
    }

    public async Task<IReadOnlyList<ParcelamentoResposta>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var parcelamentos = await _repository.ListarPorUsuarioAsync(_usuarioAtual.UsuarioId, cancellationToken);
        return parcelamentos.Select(Mapear).ToList();
    }

    public async Task<ParcelamentoResposta> CriarAsync(CriarParcelamentoRequisicao request, CancellationToken cancellationToken = default)
    {
        var parcelamento = Parcelamento.Criar(
            _usuarioAtual.UsuarioId,
            request.Descricao,
            request.ValorTotal,
            request.NumeroParcelas,
            request.DataCompra,
            request.DiaVencimentoParcela,
            request.DataPrimeiraParcela);

        await _repository.AdicionarAsync(parcelamento, cancellationToken);
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
        return Mapear(parcelamento);
    }

    public async Task PagarParcelaAsync(Guid parcelamentoId, int numeroParcela, CancellationToken cancellationToken = default)
    {
        var parcelamento = await ObterAsync(parcelamentoId, cancellationToken);
        var parcela = parcelamento.Parcelas.FirstOrDefault(p => p.Numero == numeroParcela)
            ?? throw new NotFoundException("Parcela não encontrada.");

        parcela.Concluir();
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
    }

    public async Task CancelarParcelasFuturasAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var parcelamento = await ObterAsync(id, cancellationToken);
        parcelamento.CancelarParcelasFuturas(_relogio.Hoje());
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
    }

    private async Task<Parcelamento> ObterAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _repository.ObterPorIdAsync(id, _usuarioAtual.UsuarioId, cancellationToken)
            ?? throw new NotFoundException("Parcelamento não encontrado.");
    }

    private static ParcelamentoResposta Mapear(Parcelamento parcelamento) =>
        new(
            parcelamento.Id,
            parcelamento.Descricao,
            parcelamento.ValorTotal,
            parcelamento.NumeroParcelas,
            parcelamento.DataCompra,
            parcelamento.DiaVencimentoParcela,
            parcelamento.Parcelas.Select(p => new ParcelaResposta(p.Numero, p.Valor, p.DataVencimento, p.Status)).ToList());
}
