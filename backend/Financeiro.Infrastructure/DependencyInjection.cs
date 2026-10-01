using System.Text;
using Financeiro.Application.Interfaces;
using Financeiro.Domain;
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
        services.AddSingleton<IRelogio, RelogioSistema>();
        services.AddSingleton<AuditoriaCriacaoInterceptor>();
        services.AddDbContext<FinanceiroDbContext>((sp, options) =>
        {
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            options.AddInterceptors(sp.GetRequiredService<AuditoriaCriacaoInterceptor>());
        });

        services.AddHttpContextAccessor();
        services.AddScoped<IUsuarioAtualService, UsuarioAtualService>();
        services.AddScoped<IServicoToken, ServicoTokenJwt>();
        services.AddScoped<IHasheadorSenha, HasheadorSenhaBcrypt>();

        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IPerfilFinanceiroRepository, PerfilFinanceiroRepository>();
        services.AddScoped<IReceitaRepository, ReceitaRepository>();
        services.AddScoped<IReceitaRecorrenteRepository, ReceitaRecorrenteRepository>();
        services.AddScoped<IDespesaRepository, DespesaRepository>();
        services.AddScoped<IDespesaRecorrenteRepository, DespesaRecorrenteRepository>();
        services.AddScoped<IParcelamentoRepository, ParcelamentoRepository>();
        services.AddScoped<IMovimentacaoReservaRepository, MovimentacaoReservaRepository>();
        services.AddScoped<IAporteRecorrenteRepository, AporteRecorrenteRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        var jwtKey = configuration["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(jwtKey)
            || jwtKey.StartsWith("CHANGE_ME", StringComparison.OrdinalIgnoreCase)
            || Encoding.UTF8.GetByteCount(jwtKey) < 32)
        {
            throw new InvalidOperationException(
                "Jwt:Key não configurada ou insegura. Defina uma chave com no mínimo 32 caracteres via user-secrets ou variável de ambiente (Jwt__Key).");
        }
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ClockSkew = TimeSpan.FromMinutes(1),
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
                };
            });

        services.AddAuthorization();

        return services;
    }
}
