using Financeiro.Application.DTOs.Auth;

namespace Financeiro.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResposta> RegistrarAsync(RegistrarRequisicao request, CancellationToken cancellationToken = default);
    Task<AuthResposta> LoginAsync(LoginRequisicao request, CancellationToken cancellationToken = default);
    Task<UsuarioResposta> ObterUsuarioAtualAsync(Guid usuarioId, CancellationToken cancellationToken = default);
}
