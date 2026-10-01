using Microsoft.AspNetCore.Mvc;

namespace Financeiro.Api.Controllers;

/// <summary>Contrato de erro padrão da API. O front lê <c>message</c>; <c>codigo</c> é estável para tratamento programático.</summary>
public record ErroResposta(string Message, string Codigo, IDictionary<string, string[]>? Erros = null);

[ApiController]
[Produces("application/json")]
[ProducesResponseType(typeof(ErroResposta), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ErroResposta), StatusCodes.Status500InternalServerError)]
public abstract class ApiControllerBase : ControllerBase
{
    /// <summary>201 sem Location (para recursos que ainda não possuem GET por id).</summary>
    protected ObjectResult Criado<T>(T recurso) => StatusCode(StatusCodes.Status201Created, recurso);
}

/// <summary>Base para controllers que exigem usuário autenticado.</summary>
[Microsoft.AspNetCore.Authorization.Authorize]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ErroResposta), StatusCodes.Status404NotFound)]
public abstract class ApiControllerAutenticadoBase : ApiControllerBase
{
}
