namespace Financeiro.Application.DTOs.Auth;

public record RegistrarRequest(string Nome, string Email, string Senha);
public record LoginRequest(string Email, string Senha);
public record AuthResponse(string Token, Guid UsuarioId, string Nome, string Email);
public record UsuarioResponse(Guid Id, string Nome, string Email);
