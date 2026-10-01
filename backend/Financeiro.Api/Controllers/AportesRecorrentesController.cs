using Financeiro.Application.DTOs.AportesRecorrentes;
using Financeiro.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Financeiro.Api.Controllers;

[ApiController]
[Route("api/aportes-recorrentes")]
[Authorize]
public class AportesRecorrentesController : ControllerBase
{
    private readonly IAporteRecorrenteService _service;

    public AportesRecorrentesController(IAporteRecorrenteService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AporteRecorrenteResponse>>> Listar(CancellationToken cancellationToken)
    {
        var aportes = await _service.ListarAsync(cancellationToken);
        return Ok(aportes);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AporteRecorrenteResponse>> ObterPorId(Guid id, CancellationToken cancellationToken)
    {
        var aporte = await _service.ObterPorIdAsync(id, cancellationToken);
        return Ok(aporte);
    }

    [HttpPost]
    public async Task<ActionResult<AporteRecorrenteResponse>> Criar(CriarAporteRecorrenteRequest request, CancellationToken cancellationToken)
    {
        var aporte = await _service.CriarAsync(request, cancellationToken);
        return CreatedAtAction(nameof(ObterPorId), new { id = aporte.Id }, aporte);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<AporteRecorrenteResponse>> Atualizar(Guid id, AtualizarAporteRecorrenteRequest request, CancellationToken cancellationToken)
    {
        var aporte = await _service.AtualizarAsync(id, request, cancellationToken);
        return Ok(aporte);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Desativar(Guid id, CancellationToken cancellationToken)
    {
        await _service.DesativarAsync(id, cancellationToken);
        return NoContent();
    }
}
