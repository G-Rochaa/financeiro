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
    private readonly IUsuarioAtualService _usuarioAtual;

    public ReceitaRecorrenteService(
        IReceitaRecorrenteRepository repository,
        IUnitOfWork unitOfWork,
        IUsuarioAtualService usuarioAtual)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _usuarioAtual = usuarioAtual;
    }

    public async Task<IReadOnlyList<ReceitaRecorrenteResposta>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var items = await _repository.ListarPorUsuarioAsync(_usuarioAtual.UsuarioId, cancellationToken);
        return items.Select(Mapear).ToList();
    }

    public async Task<ReceitaRecorrenteResposta> CriarAsync(CriarReceitaRecorrenteRequisicao request, CancellationToken cancellationToken = default)
    {
        var receita = ReceitaRecorrente.Criar(
            _usuarioAtual.UsuarioId,
            request.Descricao,
            request.Valor,
            request.DiaReferencia,
            request.DataInicio,
            request.DataFim,
            request.Categoria);

        await _repository.AdicionarAsync(receita, cancellationToken);
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
        return Mapear(receita);
    }

    public async Task<ReceitaRecorrenteResposta> AtualizarAsync(Guid id, AtualizarReceitaRecorrenteRequisicao request, CancellationToken cancellationToken = default)
    {
        var receita = await ObterAsync(id, cancellationToken);
        receita.Atualizar(request.Descricao, request.Valor, request.DiaReferencia, request.DataInicio, request.DataFim, request.Categoria);
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
        return Mapear(receita);
    }

    public async Task DesativarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var receita = await ObterAsync(id, cancellationToken);
        receita.Desativar();
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
    }

    private async Task<ReceitaRecorrente> ObterAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _repository.ObterPorIdAsync(id, _usuarioAtual.UsuarioId, cancellationToken)
            ?? throw new NotFoundException("Receita recorrente não encontrada.");
    }

    private static ReceitaRecorrenteResposta Mapear(ReceitaRecorrente receita) =>
        new(receita.Id, receita.Descricao, receita.Valor, receita.DiaReferencia, receita.DataInicio, receita.DataFim, receita.Categoria, receita.Ativa);
}
