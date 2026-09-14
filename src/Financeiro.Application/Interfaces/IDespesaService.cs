using Financeiro.Application.DTOs.Despesas;

namespace Financeiro.Application.Interfaces;

public interface IDespesaService
{
    Task<IReadOnlyList<DespesaResponse>> ListarAsync(CancellationToken cancellationToken = default);
    Task<DespesaResponse> CriarAsync(CriarDespesaRequest request, CancellationToken cancellationToken = default);
    Task<DespesaResponse> AtualizarAsync(Guid id, AtualizarDespesaRequest request, CancellationToken cancellationToken = default);
    Task ConcluirAsync(Guid id, CancellationToken cancellationToken = default);
    Task CancelarAsync(Guid id, CancellationToken cancellationToken = default);
}
