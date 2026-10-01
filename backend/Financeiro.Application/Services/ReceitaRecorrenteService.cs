using Financeiro.Application.DTOs.Receitas;
using Financeiro.Application.Exceptions;
using Financeiro.Application.Interfaces;
using Financeiro.Domain.Entities;
using Financeiro.Domain.Repositories;

namespace Financeiro.Application.Services;

public class ReceitaRecorrenteService : IReceitaRecorrenteService
{
    private readonly IReceitaRecorrenteRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;

    public ReceitaRecorrenteService(
        IReceitaRecorrenteRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<ReceitaRecorrenteResponse>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var items = await _repository.ListarPorUsuarioAsync(_currentUser.UsuarioId, cancellationToken);
        return items.Select(Map).ToList();
    }

    public async Task<ReceitaRecorrenteResponse> CriarAsync(CriarReceitaRecorrenteRequest request, CancellationToken cancellationToken = default)
    {
        var receita = ReceitaRecorrente.Criar(
            _currentUser.UsuarioId,
            request.Descricao,
            request.Valor,
            request.DiaReferencia,
            request.DataInicio,
            request.DataFim,
            request.Categoria);

        await _repository.AdicionarAsync(receita, cancellationToken);
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
        return Map(receita);
    }

    public async Task<ReceitaRecorrenteResponse> AtualizarAsync(Guid id, AtualizarReceitaRecorrenteRequest request, CancellationToken cancellationToken = default)
    {
        var receita = await ObterAsync(id, cancellationToken);
        receita.Atualizar(request.Descricao, request.Valor, request.DiaReferencia, request.DataInicio, request.DataFim, request.Categoria);
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
        return Map(receita);
    }

    public async Task DesativarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var receita = await ObterAsync(id, cancellationToken);
        receita.Desativar();
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
    }

    private async Task<ReceitaRecorrente> ObterAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _repository.ObterPorIdAsync(id, _currentUser.UsuarioId, cancellationToken)
            ?? throw new NotFoundException("Receita recorrente não encontrada.");
    }

    private static ReceitaRecorrenteResponse Map(ReceitaRecorrente receita) =>
        new(receita.Id, receita.Descricao, receita.Valor, receita.DiaReferencia, receita.DataInicio, receita.DataFim, receita.Categoria, receita.Ativa);
}
