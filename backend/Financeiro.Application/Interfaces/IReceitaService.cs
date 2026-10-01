using Financeiro.Application.DTOs.Receitas;

namespace Financeiro.Application.Interfaces;

public interface IReceitaService
{
    Task<IReadOnlyList<ReceitaResposta>> ListarAsync(CancellationToken cancellationToken = default);
    Task<ReceitaResposta> CriarAsync(CriarReceitaRequisicao request, CancellationToken cancellationToken = default);
    Task<ReceitaResposta> AtualizarAsync(Guid id, AtualizarReceitaRequisicao request, CancellationToken cancellationToken = default);
    Task ConcluirAsync(Guid id, CancellationToken cancellationToken = default);
    Task CancelarAsync(Guid id, CancellationToken cancellationToken = default);
}
