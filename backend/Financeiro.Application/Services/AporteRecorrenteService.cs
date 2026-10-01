using Financeiro.Application.DTOs.AportesRecorrentes;
using Financeiro.Application.Exceptions;
using Financeiro.Application.Interfaces;
using Financeiro.Domain.Entities;
using Financeiro.Domain.Repositories;

namespace Financeiro.Application.Services;

public class AporteRecorrenteService : IAporteRecorrenteService
{
    private readonly IAporteRecorrenteRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUsuarioAtualService _usuarioAtual;

    public AporteRecorrenteService(
        IAporteRecorrenteRepository repository,
        IUnitOfWork unitOfWork,
        IUsuarioAtualService usuarioAtual)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _usuarioAtual = usuarioAtual;
    }

    public async Task<IReadOnlyList<AporteRecorrenteResposta>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var aportes = await _repository.ListarPorUsuarioAsync(_usuarioAtual.UsuarioId, cancellationToken);
        return aportes.Select(Mapear).ToList();
    }

    public async Task<AporteRecorrenteResposta> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var aporte = await _repository.ObterPorIdAsync(id, _usuarioAtual.UsuarioId, cancellationToken)
            ?? throw new NotFoundException("Aporte recorrente não encontrado.");
        return Mapear(aporte);
    }

    public async Task<AporteRecorrenteResposta> CriarAsync(CriarAporteRecorrenteRequisicao request, CancellationToken cancellationToken = default)
    {
        var aporte = AporteRecorrente.Criar(
            _usuarioAtual.UsuarioId,
            request.Descricao,
            request.Valor,
            request.DiaReferencia,
            request.DataInicio,
            request.DataFim);

        await _repository.AdicionarAsync(aporte, cancellationToken);
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);

        return Mapear(aporte);
    }

    public async Task<AporteRecorrenteResposta> AtualizarAsync(Guid id, AtualizarAporteRecorrenteRequisicao request, CancellationToken cancellationToken = default)
    {
        var aporte = await _repository.ObterPorIdAsync(id, _usuarioAtual.UsuarioId, cancellationToken)
            ?? throw new NotFoundException("Aporte recorrente não encontrado.");

        aporte.Atualizar(request.Descricao, request.Valor, request.DiaReferencia, request.DataInicio, request.DataFim);
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
        return Mapear(aporte);
    }

    public async Task AtivarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var aporte = await _repository.ObterPorIdAsync(id, _usuarioAtual.UsuarioId, cancellationToken)
            ?? throw new NotFoundException("Aporte recorrente não encontrado.");

        aporte.Ativar();
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
    }

    public async Task DesativarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var aporte = await _repository.ObterPorIdAsync(id, _usuarioAtual.UsuarioId, cancellationToken)
            ?? throw new NotFoundException("Aporte recorrente não encontrado.");

        aporte.Desativar();
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
    }

    private static AporteRecorrenteResposta Mapear(AporteRecorrente aporte) =>
        new(aporte.Id, aporte.Descricao, aporte.Valor, aporte.DiaReferencia, aporte.DataInicio, aporte.DataFim, aporte.Ativa);
}
