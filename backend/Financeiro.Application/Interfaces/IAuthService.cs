using Financeiro.Application.DTOs.Auth;

namespace Financeiro.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> RegistrarAsync(RegistrarRequest request, CancellationToken cancellationToken = default);
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<UsuarioResponse> ObterUsuarioAtualAsync(Guid usuarioId, CancellationToken cancellationToken = default);
}
