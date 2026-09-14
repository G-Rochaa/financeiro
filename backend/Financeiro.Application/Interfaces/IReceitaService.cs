using Financeiro.Application.DTOs.Receitas;

namespace Financeiro.Application.Interfaces;

public interface IReceitaService
{
    Task<IReadOnlyList<ReceitaResponse>> ListarAsync(CancellationToken cancellationToken = default);
    Task<ReceitaResponse> CriarAsync(CriarReceitaRequest request, CancellationToken cancellationToken = default);
    Task<ReceitaResponse> AtualizarAsync(Guid id, AtualizarReceitaRequest request, CancellationToken cancellationToken = default);
    Task ConcluirAsync(Guid id, CancellationToken cancellationToken = default);
    Task CancelarAsync(Guid id, CancellationToken cancellationToken = default);
}
