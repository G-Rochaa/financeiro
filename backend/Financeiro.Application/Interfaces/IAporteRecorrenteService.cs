using Financeiro.Application.DTOs.AportesRecorrentes;

namespace Financeiro.Application.Interfaces;

public interface IAporteRecorrenteService
{
    Task<IReadOnlyList<AporteRecorrenteResposta>> ListarAsync(CancellationToken cancellationToken = default);
    Task<AporteRecorrenteResposta> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<AporteRecorrenteResposta> CriarAsync(CriarAporteRecorrenteRequisicao request, CancellationToken cancellationToken = default);
    Task<AporteRecorrenteResposta> AtualizarAsync(Guid id, AtualizarAporteRecorrenteRequisicao request, CancellationToken cancellationToken = default);
    Task DesativarAsync(Guid id, CancellationToken cancellationToken = default);
    Task AtivarAsync(Guid id, CancellationToken cancellationToken = default);
}
