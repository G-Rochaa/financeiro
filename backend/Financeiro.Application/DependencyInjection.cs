using Financeiro.Application.Interfaces;
using Financeiro.Application.Services;
using Financeiro.Domain.Projecao;
using Microsoft.Extensions.DependencyInjection;

namespace Financeiro.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IMotorProjecaoFinanceira, MotorProjecaoFinanceira>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IPerfilFinanceiroService, PerfilFinanceiroService>();
        services.AddScoped<IReceitaService, ReceitaService>();
        services.AddScoped<IReceitaRecorrenteService, ReceitaRecorrenteService>();
        services.AddScoped<IDespesaService, DespesaService>();
        services.AddScoped<IDespesaRecorrenteService, DespesaRecorrenteService>();
        services.AddScoped<IParcelamentoService, ParcelamentoService>();
        services.AddScoped<IProjecaoService, ProjecaoService>();
        services.AddScoped<IAporteRecorrenteService, AporteRecorrenteService>();

        return services;
    }
}
