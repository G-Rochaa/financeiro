using Financeiro.Application.DTOs.Perfil;

namespace Financeiro.Application.Interfaces;

public interface IPerfilFinanceiroService
{
    Task<PerfilFinanceiroResponse> ObterAsync(CancellationToken cancellationToken = default);
    Task<PerfilFinanceiroResponse> AtualizarAsync(AtualizarPerfilRequest request, CancellationToken cancellationToken = default);
    Task<MovimentacaoReservaResponse> RegistrarMovimentacaoReservaAsync(RegistrarMovimentacaoReservaRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MovimentacaoReservaResponse>> ListarMovimentacoesReservaAsync(CancellationToken cancellationToken = default);
}
