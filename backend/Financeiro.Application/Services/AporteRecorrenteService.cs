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
    private readonly ICurrentUserService _currentUser;

    public AporteRecorrenteService(
        IAporteRecorrenteRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<AporteRecorrenteResponse>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var aportes = await _repository.ListarPorUsuarioAsync(_currentUser.UsuarioId, cancellationToken);
        return aportes.Select(Map).ToList();
    }

    public async Task<AporteRecorrenteResponse> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var aporte = await _repository.ObterPorIdAsync(id, _currentUser.UsuarioId, cancellationToken)
            ?? throw new NotFoundException("Aporte recorrente não encontrado.");
        return Map(aporte);
    }

    public async Task<AporteRecorrenteResponse> CriarAsync(CriarAporteRecorrenteRequest request, CancellationToken cancellationToken = default)
    {
        var aporte = AporteRecorrente.Criar(
            _currentUser.UsuarioId,
            request.Descricao,
            request.Valor,
            request.DiaReferencia,
            request.DataInicio,
            request.DataFim);

        await _repository.AdicionarAsync(aporte, cancellationToken);
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);

        return Map(aporte);
    }

    public async Task<AporteRecorrenteResponse> AtualizarAsync(Guid id, AtualizarAporteRecorrenteRequest request, CancellationToken cancellationToken = default)
    {
        var aporte = await _repository.ObterPorIdAsync(id, _currentUser.UsuarioId, cancellationToken)
            ?? throw new NotFoundException("Aporte recorrente não encontrado.");

        aporte.Atualizar(request.Descricao, request.Valor, request.DiaReferencia, request.DataInicio, request.DataFim);
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
        return Map(aporte);
    }

    public async Task AtivarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var aporte = await _repository.ObterPorIdAsync(id, _currentUser.UsuarioId, cancellationToken)
            ?? throw new NotFoundException("Aporte recorrente não encontrado.");

        aporte.Ativar();
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
    }

    public async Task DesativarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var aporte = await _repository.ObterPorIdAsync(id, _currentUser.UsuarioId, cancellationToken)
            ?? throw new NotFoundException("Aporte recorrente não encontrado.");

        aporte.Desativar();
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);
    }

    private static AporteRecorrenteResponse Map(AporteRecorrente aporte) =>
        new(aporte.Id, aporte.Descricao, aporte.Valor, aporte.DiaReferencia, aporte.DataInicio, aporte.DataFim, aporte.Ativa);
}
