using Financeiro.Application.DTOs.Parcelamentos;

namespace Financeiro.Application.Interfaces;

public interface IParcelamentoService
{
    Task<IReadOnlyList<ParcelamentoResposta>> ListarAsync(CancellationToken cancellationToken = default);
    Task<ParcelamentoResposta> CriarAsync(CriarParcelamentoRequisicao request, CancellationToken cancellationToken = default);
    Task PagarParcelaAsync(Guid parcelamentoId, int numeroParcela, CancellationToken cancellationToken = default);
    Task CancelarParcelasFuturasAsync(Guid id, CancellationToken cancellationToken = default);
}
