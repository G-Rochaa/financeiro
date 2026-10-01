using Financeiro.Application.DTOs.Receitas;
using Financeiro.Application.Exceptions;
using Financeiro.Application.Interfaces;
using Financeiro.Domain.Entities;
using Financeiro.Domain.Repositories;

namespace Financeiro.Application.Services;

public class ReceitaService : IReceitaService
{
    private readonly IReceitaRepository _receitaRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;

    public ReceitaService(
        IReceitaRepository receitaRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser)
    {
        _receitaRepository = receitaRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<ReceitaResponse>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var receitas = await _receitaRepository.ListarPorUsuarioAsync(_currentUser.UsuarioId, cancellationToken);
        return receitas.Select(Map).ToList();
    }

    public async Task<ReceitaResponse> CriarAsync(CriarReceitaRequest request, CancellationToken cancellationToken = default)
    {
        var receita = Receita.Criar(_currentUser.UsuarioId, request.Descricao, request.Valor, request.DataPrevista, request.Categoria);
        await _receitaRepository.AdicionarAsync(receita, cancellationToken);
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
        return Map(receita);
    }

    public async Task<ReceitaResponse> AtualizarAsync(Guid id, AtualizarReceitaRequest request, CancellationToken cancellationToken = default)
    {
        var receita = await ObterAsync(id, cancellationToken);
        receita.Atualizar(request.Descricao, request.Valor, request.DataPrevista, request.Categoria);
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
        return Map(receita);
    }

    public async Task ConcluirAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var receita = await ObterAsync(id, cancellationToken);
        receita.Concluir();
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
    }

    public async Task CancelarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var receita = await ObterAsync(id, cancellationToken);
        receita.Cancelar();
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
    }

    private async Task<Receita> ObterAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _receitaRepository.ObterPorIdAsync(id, _currentUser.UsuarioId, cancellationToken)
            ?? throw new NotFoundException("Receita não encontrada.");
    }

    private static ReceitaResponse Map(Receita receita) =>
        new(receita.Id, receita.Descricao, receita.Valor, receita.DataPrevista, receita.Categoria, receita.Status);
}
