using Financeiro.Application.DTOs.Projecao;

namespace Financeiro.Application.Interfaces;

public interface IProjecaoService
{
    Task<ProjecaoResponse> ObterProjecaoAsync(int meses = 12, CancellationToken cancellationToken = default);
}
