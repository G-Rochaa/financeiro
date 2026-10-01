using Financeiro.Application.DTOs.Despesas;
using Financeiro.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Financeiro.Api.Controllers;

[Route("api/despesas")]
public class DespesasController : ApiControllerAutenticadoBase
{
    private readonly IDespesaService _despesaService;

    public DespesasController(IDespesaService service) => _despesaService = service;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DespesaResponse>>> Listar(CancellationToken cancellationToken) =>
        Ok(await _despesaService.ListarAsync(cancellationToken));

    [HttpPost]
    [ProducesResponseType(typeof(DespesaResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<DespesaResponse>> Criar([FromBody] CriarDespesaRequest request, CancellationToken cancellationToken) =>
        Criado(await _despesaService.CriarAsync(request, cancellationToken));

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<DespesaResponse>> Atualizar(Guid id, [FromBody] AtualizarDespesaRequest request, CancellationToken cancellationToken) =>
        Ok(await _despesaService.AtualizarAsync(id, request, cancellationToken));

    [HttpPost("{id:guid}/concluir")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Concluir(Guid id, CancellationToken cancellationToken)
    {
        await _despesaService.ConcluirAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/cancelar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Cancelar(Guid id, CancellationToken cancellationToken)
    {
        await _despesaService.CancelarAsync(id, cancellationToken);
        return NoContent();
    }
}

[Route("api/despesas-recorrentes")]
public class DespesasRecorrentesController : ApiControllerAutenticadoBase
{
    private readonly IDespesaRecorrenteService _service;

    public DespesasRecorrentesController(IDespesaRecorrenteService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DespesaRecorrenteResponse>>> Listar(CancellationToken cancellationToken) =>
        Ok(await _service.ListarAsync(cancellationToken));

    [HttpPost]
    [ProducesResponseType(typeof(DespesaRecorrenteResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<DespesaRecorrenteResponse>> Criar([FromBody] CriarDespesaRecorrenteRequest request, CancellationToken cancellationToken) =>
        Criado(await _service.CriarAsync(request, cancellationToken));

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<DespesaRecorrenteResponse>> Atualizar(Guid id, [FromBody] AtualizarDespesaRecorrenteRequest request, CancellationToken cancellationToken) =>
        Ok(await _service.AtualizarAsync(id, request, cancellationToken));

    [HttpPost("{id:guid}/desativar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Desativar(Guid id, CancellationToken cancellationToken)
    {
        await _service.DesativarAsync(id, cancellationToken);
        return NoContent();
    }
}
