using Financeiro.Application.DTOs.AportesRecorrentes;

namespace Financeiro.Application.Interfaces;

public interface IAporteRecorrenteService
{
    Task<IReadOnlyList<AporteRecorrenteResponse>> ListarAsync(CancellationToken cancellationToken = default);
    Task<AporteRecorrenteResponse> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<AporteRecorrenteResponse> CriarAsync(CriarAporteRecorrenteRequest request, CancellationToken cancellationToken = default);
    Task<AporteRecorrenteResponse> AtualizarAsync(Guid id, AtualizarAporteRecorrenteRequest request, CancellationToken cancellationToken = default);
    Task DesativarAsync(Guid id, CancellationToken cancellationToken = default);
    Task AtivarAsync(Guid id, CancellationToken cancellationToken = default);
}
