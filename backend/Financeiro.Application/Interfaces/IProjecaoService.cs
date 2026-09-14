using Financeiro.Application.DTOs.Projecao;

namespace Financeiro.Application.Interfaces;

public interface IProjecaoService
{
    Task<ProjecaoResponse> ObterProjecaoAsync(int meses = 12, CancellationToken cancellationToken = default);
    Task<DashboardResponse> ObterDashboardAsync(CancellationToken cancellationToken = default);
    Task<ComparacaoProjecaoResponse> SimularCompraAsync(SimularCompraRequest request, CancellationToken cancellationToken = default);
}
