using Financeiro.Application.DTOs.Projecao;

namespace Financeiro.Application.Interfaces;

public interface IDashboardService
{
    Task<DashboardResponse> ObterDashboardAsync(CancellationToken cancellationToken = default);
}
