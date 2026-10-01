using Financeiro.Application.DTOs.Projecao;

namespace Financeiro.Application.Interfaces;

public interface ISimulacaoService
{
    Task<ComparacaoProjecaoResposta> SimularCompraAsync(SimularCompraRequisicao request, CancellationToken cancellationToken = default);
}
