using Financeiro.Application.DTOs.Despesas;
using Financeiro.Application.Exceptions;
using Financeiro.Application.Interfaces;
using Financeiro.Domain.Entities;
using Financeiro.Domain.Repositories;

namespace Financeiro.Application.Services;

public class DespesaRecorrenteService : IDespesaRecorrenteService
{
    private readonly IDespesaRecorrenteRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;

    public DespesaRecorrenteService(
        IDespesaRecorrenteRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<DespesaRecorrenteResponse>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var items = await _repository.ListarPorUsuarioAsync(_currentUser.UsuarioId, cancellationToken);
        return items.Select(Map).ToList();
    }

    public async Task<DespesaRecorrenteResponse> CriarAsync(CriarDespesaRecorrenteRequest request, CancellationToken cancellationToken = default)
    {
        var despesa = DespesaRecorrente.Criar(
            _currentUser.UsuarioId,
            request.Descricao,
            request.Valor,
            request.DiaReferencia,
            request.DataInicio,
            request.DataFim,
            request.Categoria);

        await _repository.AdicionarAsync(despesa, cancellationToken);
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
        return Map(despesa);
    }

    public async Task<DespesaRecorrenteResponse> AtualizarAsync(Guid id, AtualizarDespesaRecorrenteRequest request, CancellationToken cancellationToken = default)
    {
        var despesa = await ObterAsync(id, cancellationToken);
        despesa.Atualizar(request.Descricao, request.Valor, request.DiaReferencia, request.DataInicio, request.DataFim, request.Categoria);
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
        return Map(despesa);
    }

    public async Task DesativarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var despesa = await ObterAsync(id, cancellationToken);
        despesa.Desativar();
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
    }

    private async Task<DespesaRecorrente> ObterAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _repository.ObterPorIdAsync(id, _currentUser.UsuarioId, cancellationToken)
            ?? throw new NotFoundException("Despesa recorrente não encontrada.");
    }

    private static DespesaRecorrenteResponse Map(DespesaRecorrente despesa) =>
        new(despesa.Id, despesa.Descricao, despesa.Valor, despesa.DiaReferencia, despesa.DataInicio, despesa.DataFim, despesa.Categoria, despesa.Ativa);
}
