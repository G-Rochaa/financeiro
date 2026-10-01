using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Financeiro.Application.DTOs.Auth;
using Financeiro.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Financeiro.Api.Controllers;

[ApiController]
[EnableRateLimiting("autenticacao")]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService) => _authService = authService;

    [HttpPost("registrar")]
    [AllowAnonymous]
    public Task<AuthResponse> Registrar([FromBody] RegistrarRequest request, CancellationToken cancellationToken) =>
        _authService.RegistrarAsync(request, cancellationToken);

    [HttpPost("login")]
    [AllowAnonymous]
    public Task<AuthResponse> Login([FromBody] LoginRequest request, CancellationToken cancellationToken) =>
        _authService.LoginAsync(request, cancellationToken);

    [HttpGet("me")]
    [Authorize]
    public Task<UsuarioResponse> Me(CancellationToken cancellationToken)
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? throw new UnauthorizedAccessException();

        var usuarioId = Guid.Parse(sub);
        return _authService.ObterUsuarioAtualAsync(usuarioId, cancellationToken);
    }
}
