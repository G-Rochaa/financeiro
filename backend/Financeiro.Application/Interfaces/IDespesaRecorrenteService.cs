using Financeiro.Application.DTOs.Despesas;

namespace Financeiro.Application.Interfaces;

public interface IDespesaRecorrenteService
{
    Task<IReadOnlyList<DespesaRecorrenteResposta>> ListarAsync(CancellationToken cancellationToken = default);
    Task<DespesaRecorrenteResposta> CriarAsync(CriarDespesaRecorrenteRequisicao request, CancellationToken cancellationToken = default);
    Task<DespesaRecorrenteResposta> AtualizarAsync(Guid id, AtualizarDespesaRecorrenteRequisicao request, CancellationToken cancellationToken = default);
    Task DesativarAsync(Guid id, CancellationToken cancellationToken = default);
}
