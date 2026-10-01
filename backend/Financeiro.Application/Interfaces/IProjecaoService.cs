using Financeiro.Application.DTOs.Projecao;

namespace Financeiro.Application.Interfaces;

public interface IProjecaoService
{
    Task<ProjecaoResposta> ObterProjecaoAsync(int meses = 12, CancellationToken cancellationToken = default);
}
