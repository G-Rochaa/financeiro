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
    private readonly IUsuarioAtualService _usuarioAtual;

    public DespesaService(
        IDespesaRepository despesaRepository,
        IUnitOfWork unitOfWork,
        IUsuarioAtualService usuarioAtual)
    {
        _despesaRepository = despesaRepository;
        _unitOfWork = unitOfWork;
        _usuarioAtual = usuarioAtual;
    }

    public async Task<IReadOnlyList<DespesaResposta>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var despesas = await _despesaRepository.ListarPorUsuarioAsync(_usuarioAtual.UsuarioId, cancellationToken);
        return despesas.Select(Mapear).ToList();
    }

    public async Task<DespesaResposta> CriarAsync(CriarDespesaRequisicao request, CancellationToken cancellationToken = default)
    {
        var despesa = Despesa.Criar(_usuarioAtual.UsuarioId, request.Descricao, request.Valor, request.DataPrevista, request.Categoria);
        await _despesaRepository.AdicionarAsync(despesa, cancellationToken);
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
        return Mapear(despesa);
    }

    public async Task<DespesaResposta> AtualizarAsync(Guid id, AtualizarDespesaRequisicao request, CancellationToken cancellationToken = default)
    {
        var despesa = await ObterAsync(id, cancellationToken);
        despesa.Atualizar(request.Descricao, request.Valor, request.DataPrevista, request.Categoria);
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
        return Mapear(despesa);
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
        return await _despesaRepository.ObterPorIdAsync(id, _usuarioAtual.UsuarioId, cancellationToken)
            ?? throw new NotFoundException("Despesa não encontrada.");
    }

    private static DespesaResposta Mapear(Despesa despesa) =>
        new(despesa.Id, despesa.Descricao, despesa.Valor, despesa.DataPrevista, despesa.Categoria, despesa.Status);
}
