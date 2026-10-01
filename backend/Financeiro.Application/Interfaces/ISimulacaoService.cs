using Financeiro.Application.DTOs.Projecao;

namespace Financeiro.Application.Interfaces;

public interface ISimulacaoService
{
    Task<ComparacaoProjecaoResponse> SimularCompraAsync(SimularCompraRequest request, CancellationToken cancellationToken = default);
}
