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
    private readonly IUsuarioAtualService _usuarioAtual;

    public ReceitaService(
        IReceitaRepository receitaRepository,
        IUnitOfWork unitOfWork,
        IUsuarioAtualService usuarioAtual)
    {
        _receitaRepository = receitaRepository;
        _unitOfWork = unitOfWork;
        _usuarioAtual = usuarioAtual;
    }

    public async Task<IReadOnlyList<ReceitaResposta>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var receitas = await _receitaRepository.ListarPorUsuarioAsync(_usuarioAtual.UsuarioId, cancellationToken);
        return receitas.Select(Mapear).ToList();
    }

    public async Task<ReceitaResposta> CriarAsync(CriarReceitaRequisicao request, CancellationToken cancellationToken = default)
    {
        var receita = Receita.Criar(_usuarioAtual.UsuarioId, request.Descricao, request.Valor, request.DataPrevista, request.Categoria);
        await _receitaRepository.AdicionarAsync(receita, cancellationToken);
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
        return Mapear(receita);
    }

    public async Task<ReceitaResposta> AtualizarAsync(Guid id, AtualizarReceitaRequisicao request, CancellationToken cancellationToken = default)
    {
        var receita = await ObterAsync(id, cancellationToken);
        receita.Atualizar(request.Descricao, request.Valor, request.DataPrevista, request.Categoria);
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
        return Mapear(receita);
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
        return await _receitaRepository.ObterPorIdAsync(id, _usuarioAtual.UsuarioId, cancellationToken)
            ?? throw new NotFoundException("Receita não encontrada.");
    }

    private static ReceitaResposta Mapear(Receita receita) =>
        new(receita.Id, receita.Descricao, receita.Valor, receita.DataPrevista, receita.Categoria, receita.Status);
}
