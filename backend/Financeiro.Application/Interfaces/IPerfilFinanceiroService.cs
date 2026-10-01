using Financeiro.Application.DTOs.Perfil;

namespace Financeiro.Application.Interfaces;

public interface IPerfilFinanceiroService
{
    Task<PerfilFinanceiroResposta> ObterAsync(CancellationToken cancellationToken = default);
    Task<PerfilFinanceiroResposta> AtualizarAsync(AtualizarPerfilRequisicao request, CancellationToken cancellationToken = default);
    Task<MovimentacaoReservaResposta> RegistrarMovimentacaoReservaAsync(RegistrarMovimentacaoReservaRequisicao request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MovimentacaoReservaResposta>> ListarMovimentacoesReservaAsync(CancellationToken cancellationToken = default);
}
