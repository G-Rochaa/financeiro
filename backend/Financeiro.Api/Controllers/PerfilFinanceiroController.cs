using Financeiro.Application.DTOs.Perfil;
using Financeiro.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Financeiro.Api.Controllers;

[Route("api/perfil-financeiro")]
public class PerfilFinanceiroController : ApiControllerAutenticadoBase
{
    private readonly IPerfilFinanceiroService _perfilFinanceiroService;

    public PerfilFinanceiroController(IPerfilFinanceiroService service) => _perfilFinanceiroService = service;

    [HttpGet]
    public async Task<ActionResult<PerfilFinanceiroResponse>> Obter(CancellationToken cancellationToken) =>
        Ok(await _perfilFinanceiroService.ObterAsync(cancellationToken));

    [HttpPut]
    public async Task<ActionResult<PerfilFinanceiroResponse>> Atualizar([FromBody] AtualizarPerfilRequest request, CancellationToken cancellationToken) =>
        Ok(await _perfilFinanceiroService.AtualizarAsync(request, cancellationToken));

    [HttpGet("reserva/movimentacoes")]
    public async Task<ActionResult<IReadOnlyList<MovimentacaoReservaResponse>>> ListarMovimentacoes(CancellationToken cancellationToken) =>
        Ok(await _perfilFinanceiroService.ListarMovimentacoesReservaAsync(cancellationToken));

    [HttpPost("reserva/movimentacoes")]
    [ProducesResponseType(typeof(MovimentacaoReservaResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErroResposta), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MovimentacaoReservaResponse>> RegistrarMovimentacao(
        [FromBody] RegistrarMovimentacaoReservaRequest request,
        CancellationToken cancellationToken) =>
        Criado(await _perfilFinanceiroService.RegistrarMovimentacaoReservaAsync(request, cancellationToken));
}
