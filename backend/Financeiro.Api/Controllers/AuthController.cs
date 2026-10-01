using Financeiro.Application.DTOs.Auth;
using Financeiro.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Financeiro.Api.Controllers;

[EnableRateLimiting("autenticacao")]
[Route("api/auth")]
[ProducesResponseType(typeof(ErroResposta), StatusCodes.Status429TooManyRequests)]
public class AuthController : ApiControllerBase
{
    private readonly IAuthService _authService;
    private readonly ICurrentUserService _usuarioAtual;

    public AuthController(IAuthService authService, ICurrentUserService usuarioAtual)
    {
        _authService = authService;
        _usuarioAtual = usuarioAtual;
    }

    [HttpPost("registrar")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErroResposta), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AuthResponse>> Registrar([FromBody] RegistrarRequest request, CancellationToken cancellationToken) =>
        Criado(await _authService.RegistrarAsync(request, cancellationToken));

    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ErroResposta), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request, CancellationToken cancellationToken) =>
        Ok(await _authService.LoginAsync(request, cancellationToken));

    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UsuarioResponse>> Me(CancellationToken cancellationToken) =>
        Ok(await _authService.ObterUsuarioAtualAsync(_usuarioAtual.UsuarioId, cancellationToken));
}
