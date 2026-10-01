using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Financeiro.Application.Interfaces;
using Financeiro.Domain;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Financeiro.Infrastructure.Auth;

public class ServicoTokenJwt : IServicoToken
{
    private readonly IConfiguration _configuration;
    private readonly IRelogio _relogio;

    public ServicoTokenJwt(IConfiguration configuration, IRelogio relogio)
    {
        _configuration = configuration;
        _relogio = relogio;
    }

    public string GerarToken(Guid usuarioId, string email, string nome)
    {
        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var credenciais = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);
        var horasExpiracao = int.Parse(_configuration["Jwt:ExpirationHours"] ?? "24");

        var declaracoes = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuarioId.ToString()),
            new Claim(JwtRegisteredClaimNames.Sub, usuarioId.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, email),
            new Claim(ClaimTypes.Name, nome),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: declaracoes,
            expires: _relogio.UtcAgora.UtcDateTime.AddHours(horasExpiracao),
            signingCredentials: credenciais);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
