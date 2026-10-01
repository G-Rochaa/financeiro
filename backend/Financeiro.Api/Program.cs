using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Financeiro.Api.Controllers;
using Financeiro.Api.Middleware;
using Financeiro.Application;
using Financeiro.Domain.Exceptions;
using Financeiro.Infrastructure;
using Financeiro.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers()
    .AddJsonOptions(opcoes =>
    {
        // Enums como texto; nÃºmeros e valores inexistentes sÃ£o rejeitados.
        opcoes.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
    })
    .ConfigureApiBehaviorOptions(opcoes =>
    {
        // Erros de validaÃ§Ã£o no mesmo formato dos demais erros da API.
        opcoes.InvalidModelStateResponseFactory = contexto =>
        {
            var erros = contexto.ModelState
                .Where(e => e.Value is { Errors.Count: > 0 })
                .ToDictionary(
                    e => e.Key,
                    e => e.Value!.Errors
                        .Select(x => string.IsNullOrWhiteSpace(x.ErrorMessage) ? "Valor invÃ¡lido." : x.ErrorMessage)
                        .ToArray());

            var mensagem = erros.Values.SelectMany(v => v).FirstOrDefault() ?? "RequisiÃ§Ã£o invÃ¡lida.";
            return new BadRequestObjectResult(new ErroResposta(mensagem, CodigosErro.Validacao, erros));
        };
    });

builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins(builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? ["http://localhost:4200"])
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    // Limite global por IP.
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(contexto =>
        RateLimitPartition.GetFixedWindowLimiter(
            contexto.Connection.RemoteIpAddress?.ToString() ?? "desconhecido",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 300,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));

    // Limite restrito para login/registro (forÃ§a bruta).
    options.AddPolicy("autenticacao", contexto =>
        RateLimitPartition.GetFixedWindowLimiter(
            contexto.Connection.RemoteIpAddress?.ToString() ?? "desconhecido",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));

    options.OnRejected = async (contexto, cancellationToken) =>
    {
        contexto.HttpContext.Response.ContentType = "application/json";
        await contexto.HttpContext.Response.WriteAsJsonAsync(
            new ErroResposta("Muitas requisiÃ§Ãµes. Tente novamente em instantes.", CodigosErro.MuitasRequisicoes),
            cancellationToken);
    };
});

builder.Services.AddHsts(options =>
{
    options.MaxAge = TimeSpan.FromDays(365);
    options.IncludeSubDomains = true;
});

var app = builder.Build();

// Migrations automÃ¡ticas apenas em Development ou quando explicitamente habilitado.
if (app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("Database:MigrarAoIniciar"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<FinanceiroDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    // Em Development o front usa http://localhost:5104; redirecionar quebraria o preflight de CORS.
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.Use(async (contexto, next) =>
{
    var cabecalhos = contexto.Response.Headers;
    cabecalhos["X-Content-Type-Options"] = "nosniff";
    cabecalhos["X-Frame-Options"] = "DENY";
    cabecalhos["Referrer-Policy"] = "no-referrer";
    cabecalhos["Cache-Control"] = "no-store";
    await next();
});

// CORS antes do tratamento de exceÃ§Ã£o para que respostas de erro tambÃ©m levem os headers de CORS.
app.UseCors("Frontend");
app.UseMiddleware<TratamentoDeExcecaoMiddleware>();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program;
