using Financeiro.Application.DTOs.Despesas;

namespace Financeiro.Application.Interfaces;

public interface IDespesaService
{
    Task<IReadOnlyList<DespesaResposta>> ListarAsync(CancellationToken cancellationToken = default);
    Task<DespesaResposta> CriarAsync(CriarDespesaRequisicao request, CancellationToken cancellationToken = default);
    Task<DespesaResposta> AtualizarAsync(Guid id, AtualizarDespesaRequisicao request, CancellationToken cancellationToken = default);
    Task ConcluirAsync(Guid id, CancellationToken cancellationToken = default);
    Task CancelarAsync(Guid id, CancellationToken cancellationToken = default);
}
