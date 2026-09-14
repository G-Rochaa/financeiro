using Financeiro.Application.DTOs.Parcelamentos;

namespace Financeiro.Application.Interfaces;

public interface IParcelamentoService
{
    Task<IReadOnlyList<ParcelamentoResponse>> ListarAsync(CancellationToken cancellationToken = default);
    Task<ParcelamentoResponse> CriarAsync(CriarParcelamentoRequest request, CancellationToken cancellationToken = default);
    Task PagarParcelaAsync(Guid parcelamentoId, int numeroParcela, CancellationToken cancellationToken = default);
    Task CancelarParcelasFuturasAsync(Guid id, CancellationToken cancellationToken = default);
}
