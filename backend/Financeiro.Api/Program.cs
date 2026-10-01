using System.Threading.RateLimiting;
using Financeiro.Application;
using Financeiro.Application.Exceptions;
using Financeiro.Infrastructure;
using Financeiro.Infrastructure.Persistence;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();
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

    // Limite restrito para login/registro (força bruta).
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
            new { message = "Muitas requisições. Tente novamente em instantes." }, cancellationToken);
    };
});

builder.Services.AddHsts(options =>
{
    options.MaxAge = TimeSpan.FromDays(365);
    options.IncludeSubDomains = true;
});

var app = builder.Build();

// Migrations automáticas apenas em Development ou quando explicitamente habilitado.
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

// CORS antes do tratamento de exceção para que respostas de erro também levem os headers de CORS.
app.UseCors("Frontend");
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program;

internal sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // O cliente cancelou a requisição (ex.: navegou para outra tela). Não é erro.
            logger.LogDebug("Requisição cancelada pelo cliente: {Caminho}", context.Request.Path);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex, logger);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception, ILogger logger)
    {
        logger.LogError(exception, "Erro não tratado");

        var (status, message) = exception switch
        {
            NotFoundException notFound => (StatusCodes.Status404NotFound, notFound.Message),
            ConflictException conflict => (StatusCodes.Status409Conflict, conflict.Message),
            UnauthorizedApplicationException unauthorized => (StatusCodes.Status401Unauthorized, unauthorized.Message),
            Financeiro.Application.Exceptions.ApplicationException appEx => (StatusCodes.Status400BadRequest, appEx.Message),
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Não autorizado."),
            ArgumentException argEx => (StatusCodes.Status400BadRequest, argEx.Message),
            DbUpdateConcurrencyException => (StatusCodes.Status409Conflict, "Os dados foram alterados por outra operação. Tente novamente."),
            DbUpdateException { InnerException: Microsoft.Data.SqlClient.SqlException { Number: 2601 or 2627 } } =>
                (StatusCodes.Status409Conflict, "Registro já existe."),
            _ => (StatusCodes.Status500InternalServerError, "Erro interno do servidor.")
        };

        if (context.Response.HasStarted)
            return Task.CompletedTask;

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = status;
        return context.Response.WriteAsJsonAsync(new { message });
    }
}
