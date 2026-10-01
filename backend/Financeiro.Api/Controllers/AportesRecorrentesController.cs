using Financeiro.Application.DTOs.AportesRecorrentes;
using Financeiro.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Financeiro.Api.Controllers;

[Route("api/aportes-recorrentes")]
public class AportesRecorrentesController : ApiControllerAutenticadoBase
{
    private readonly IAporteRecorrenteService _service;

    public AportesRecorrentesController(IAporteRecorrenteService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AporteRecorrenteResposta>>> Listar(CancellationToken cancellationToken) =>
        Ok(await _service.ListarAsync(cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AporteRecorrenteResposta>> ObterPorId(Guid id, CancellationToken cancellationToken) =>
        Ok(await _service.ObterPorIdAsync(id, cancellationToken));

    [HttpPost]
    [ProducesResponseType(typeof(AporteRecorrenteResposta), StatusCodes.Status201Created)]
    public async Task<ActionResult<AporteRecorrenteResposta>> Criar([FromBody] CriarAporteRecorrenteRequisicao request, CancellationToken cancellationToken)
    {
        var aporte = await _service.CriarAsync(request, cancellationToken);
        return CreatedAtAction(nameof(ObterPorId), new { id = aporte.Id }, aporte);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<AporteRecorrenteResposta>> Atualizar(Guid id, [FromBody] AtualizarAporteRecorrenteRequisicao request, CancellationToken cancellationToken) =>
        Ok(await _service.AtualizarAsync(id, request, cancellationToken));

    [HttpPost("{id:guid}/ativar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Ativar(Guid id, CancellationToken cancellationToken)
    {
        await _service.AtivarAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Desativar(Guid id, CancellationToken cancellationToken)
    {
        await _service.DesativarAsync(id, cancellationToken);
        return NoContent();
    }
}
