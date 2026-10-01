using Financeiro.Application.DTOs.Projecao;

namespace Financeiro.Application.Interfaces;

public interface IDashboardService
{
    Task<DashboardResposta> ObterDashboardAsync(CancellationToken cancellationToken = default);
}
