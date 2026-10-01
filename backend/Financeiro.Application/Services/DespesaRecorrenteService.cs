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
    private readonly IUsuarioAtualService _usuarioAtual;

    public DespesaRecorrenteService(
        IDespesaRecorrenteRepository repository,
        IUnitOfWork unitOfWork,
        IUsuarioAtualService usuarioAtual)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _usuarioAtual = usuarioAtual;
    }

    public async Task<IReadOnlyList<DespesaRecorrenteResposta>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var items = await _repository.ListarPorUsuarioAsync(_usuarioAtual.UsuarioId, cancellationToken);
        return items.Select(Mapear).ToList();
    }

    public async Task<DespesaRecorrenteResposta> CriarAsync(CriarDespesaRecorrenteRequisicao request, CancellationToken cancellationToken = default)
    {
        var despesa = DespesaRecorrente.Criar(
            _usuarioAtual.UsuarioId,
            request.Descricao,
            request.Valor,
            request.DiaReferencia,
            request.DataInicio,
            request.DataFim,
            request.Categoria);

        await _repository.AdicionarAsync(despesa, cancellationToken);
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
        return Mapear(despesa);
    }

    public async Task<DespesaRecorrenteResposta> AtualizarAsync(Guid id, AtualizarDespesaRecorrenteRequisicao request, CancellationToken cancellationToken = default)
    {
        var despesa = await ObterAsync(id, cancellationToken);
        despesa.Atualizar(request.Descricao, request.Valor, request.DiaReferencia, request.DataInicio, request.DataFim, request.Categoria);
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
        return Mapear(despesa);
    }

    public async Task DesativarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var despesa = await ObterAsync(id, cancellationToken);
        despesa.Desativar();
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
    }

    private async Task<DespesaRecorrente> ObterAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _repository.ObterPorIdAsync(id, _usuarioAtual.UsuarioId, cancellationToken)
            ?? throw new NotFoundException("Despesa recorrente não encontrada.");
    }

    private static DespesaRecorrenteResposta Mapear(DespesaRecorrente despesa) =>
        new(despesa.Id, despesa.Descricao, despesa.Valor, despesa.DiaReferencia, despesa.DataInicio, despesa.DataFim, despesa.Categoria, despesa.Ativa);
}
