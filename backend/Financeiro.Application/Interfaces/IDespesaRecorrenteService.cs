using Financeiro.Application.DTOs.Despesas;

namespace Financeiro.Application.Interfaces;

public interface IDespesaRecorrenteService
{
    Task<IReadOnlyList<DespesaRecorrenteResponse>> ListarAsync(CancellationToken cancellationToken = default);
    Task<DespesaRecorrenteResponse> CriarAsync(CriarDespesaRecorrenteRequest request, CancellationToken cancellationToken = default);
    Task<DespesaRecorrenteResponse> AtualizarAsync(Guid id, AtualizarDespesaRecorrenteRequest request, CancellationToken cancellationToken = default);
    Task DesativarAsync(Guid id, CancellationToken cancellationToken = default);
}
