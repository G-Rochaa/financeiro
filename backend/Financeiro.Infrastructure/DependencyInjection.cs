using System.Text;
using Financeiro.Application.Interfaces;
using Financeiro.Domain.Repositories;
using Financeiro.Infrastructure.Auth;
using Financeiro.Infrastructure.Persistence;
using Financeiro.Infrastructure.Persistence.Repositories;
using Financeiro.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Financeiro.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<FinanceiroDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<ITokenService, JwtTokenService>();
        services.AddScoped<IPasswordHasher, BcryptPasswordHasher>();
        services.AddScoped<IProjecaoContextBuilder, ProjecaoContextBuilder>();

        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IPerfilFinanceiroRepository, PerfilFinanceiroRepository>();
        services.AddScoped<IReceitaRepository, ReceitaRepository>();
        services.AddScoped<IReceitaRecorrenteRepository, ReceitaRecorrenteRepository>();
        services.AddScoped<IDespesaRepository, DespesaRepository>();
        services.AddScoped<IDespesaRecorrenteRepository, DespesaRecorrenteRepository>();
        services.AddScoped<IParcelamentoRepository, ParcelamentoRepository>();
        services.AddScoped<IMovimentacaoReservaRepository, MovimentacaoReservaRepository>();
        services.AddScoped<IAporteRecorrenteRepository, AporteRecorrenteRepository>();

        var jwtKey = configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key não configurada.");
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
                };
            });

        services.AddAuthorization();

        return services;
    }
}
