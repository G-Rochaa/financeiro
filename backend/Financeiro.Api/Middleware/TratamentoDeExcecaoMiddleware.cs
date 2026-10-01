using Financeiro.Api.Controllers;
using Financeiro.Application.Exceptions;
using Financeiro.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Financeiro.Api.Middleware;

/// <summary>Converte exceções em respostas JSON padronizadas (<see cref="ErroResposta"/>).</summary>
public sealed class TratamentoDeExcecaoMiddleware(RequestDelegate proximo, ILogger<TratamentoDeExcecaoMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext contexto)
    {
        try
        {
            await proximo(contexto);
        }
        catch (OperationCanceledException) when (contexto.RequestAborted.IsCancellationRequested)
        {
            // O cliente cancelou a requisição (ex.: navegou para outra tela). Não é erro.
            logger.LogDebug("Requisição cancelada pelo cliente: {Caminho}", contexto.Request.Path);
        }
        catch (Exception excecao)
        {
            await TratarAsync(contexto, excecao);
        }
    }

    private async Task TratarAsync(HttpContext contexto, Exception excecao)
    {
        var (status, resposta) = Mapear(excecao);

        if (status >= StatusCodes.Status500InternalServerError)
            logger.LogError(excecao, "Erro não tratado em {Metodo} {Caminho}", contexto.Request.Method, contexto.Request.Path);
        else
            logger.LogWarning("Requisição rejeitada ({Status} {Codigo}): {Mensagem}", status, resposta.Codigo, resposta.Message);

        if (contexto.Response.HasStarted)
            return;

        contexto.Response.Clear();
        contexto.Response.StatusCode = status;
        await contexto.Response.WriteAsJsonAsync(resposta);
    }

    private static (int Status, ErroResposta Resposta) Mapear(Exception excecao) => excecao switch
    {
        NotFoundException e => (StatusCodes.Status404NotFound, new ErroResposta(e.Message, e.Codigo)),
        ConflictException e => (StatusCodes.Status409Conflict, new ErroResposta(e.Message, e.Codigo)),
        UnauthorizedApplicationException e => (StatusCodes.Status401Unauthorized, new ErroResposta(e.Message, e.Codigo)),
        AplicacaoException e => (StatusCodes.Status400BadRequest, new ErroResposta(e.Message, e.Codigo)),
        DominioException e => (StatusCodes.Status400BadRequest, new ErroResposta(e.Message, e.Codigo)),
        UnauthorizedAccessException => (StatusCodes.Status401Unauthorized,
            new ErroResposta("Não autorizado.", CodigosErro.NaoAutorizado)),
        DbUpdateConcurrencyException => (StatusCodes.Status409Conflict,
            new ErroResposta("Os dados foram alterados por outra operação. Tente novamente.", CodigosErro.Conflito)),
        DbUpdateException { InnerException: Microsoft.Data.SqlClient.SqlException { Number: 2601 or 2627 } } =>
            (StatusCodes.Status409Conflict, new ErroResposta("Registro já existe.", CodigosErro.Conflito)),
        _ => (StatusCodes.Status500InternalServerError,
            new ErroResposta("Erro interno do servidor.", CodigosErro.ErroInterno))
    };
}
