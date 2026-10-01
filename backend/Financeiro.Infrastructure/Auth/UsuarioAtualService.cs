using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Financeiro.Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Financeiro.Infrastructure.Auth;

public class UsuarioAtualService : IUsuarioAtualService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UsuarioAtualService(IHttpContextAccessor httpContextAccessor) =>
        _httpContextAccessor = httpContextAccessor;

    public Guid UsuarioId
    {
        get
        {
            var valorIdentificador = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? _httpContextAccessor.HttpContext?.User.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if (string.IsNullOrWhiteSpace(valorIdentificador) || !Guid.TryParse(valorIdentificador, out var usuarioId))
                throw new UnauthorizedAccessException("Usuário não autenticado.");

            return usuarioId;
        }
    }
}
