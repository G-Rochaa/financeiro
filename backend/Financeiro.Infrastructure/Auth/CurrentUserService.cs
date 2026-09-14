using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Financeiro.Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Financeiro.Infrastructure.Auth;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor) =>
        _httpContextAccessor = httpContextAccessor;

    public Guid UsuarioId
    {
        get
        {
            var sub = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? _httpContextAccessor.HttpContext?.User.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if (string.IsNullOrWhiteSpace(sub) || !Guid.TryParse(sub, out var usuarioId))
                throw new UnauthorizedAccessException("Usuário não autenticado.");

            return usuarioId;
        }
    }
}
