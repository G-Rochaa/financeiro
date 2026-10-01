using Financeiro.Application.DTOs.Despesas;
using Financeiro.Application.Exceptions;
using Financeiro.Application.Interfaces;
using Financeiro.Domain.Entities;
using Financeiro.Domain.Repositories;

namespace Financeiro.Application.Services;

public class DespesaService : IDespesaService
{
    private readonly IDespesaRepository _despesaRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;

    public DespesaService(
        IDespesaRepository despesaRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser)
    {
        _despesaRepository = despesaRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<DespesaResponse>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var despesas = await _despesaRepository.ListarPorUsuarioAsync(_currentUser.UsuarioId, cancellationToken);
        return despesas.Select(Map).ToList();
    }

    public async Task<DespesaResponse> CriarAsync(CriarDespesaRequest request, CancellationToken cancellationToken = default)
    {
        var despesa = Despesa.Criar(_currentUser.UsuarioId, request.Descricao, request.Valor, request.DataPrevista, request.Categoria);
        await _despesaRepository.AdicionarAsync(despesa, cancellationToken);
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
        return Map(despesa);
    }

    public async Task<DespesaResponse> AtualizarAsync(Guid id, AtualizarDespesaRequest request, CancellationToken cancellationToken = default)
    {
        var despesa = await ObterAsync(id, cancellationToken);
        despesa.Atualizar(request.Descricao, request.Valor, request.DataPrevista, request.Categoria);
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
        return Map(despesa);
    }

    public async Task ConcluirAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var despesa = await ObterAsync(id, cancellationToken);
        despesa.Concluir();
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
    }

    public async Task CancelarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var despesa = await ObterAsync(id, cancellationToken);
        despesa.Cancelar();
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
    }

    private async Task<Despesa> ObterAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _despesaRepository.ObterPorIdAsync(id, _currentUser.UsuarioId, cancellationToken)
            ?? throw new NotFoundException("Despesa não encontrada.");
    }

    private static DespesaResponse Map(Despesa despesa) =>
        new(despesa.Id, despesa.Descricao, despesa.Valor, despesa.DataPrevista, despesa.Categoria, despesa.Status);
}
