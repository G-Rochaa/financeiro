using Financeiro.Application.DTOs.Receitas;
using Financeiro.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Financeiro.Api.Controllers;

[Route("api/receitas")]
public class ReceitasController : ApiControllerAutenticadoBase
{
    private readonly IReceitaService _receitaService;

    public ReceitasController(IReceitaService service) => _receitaService = service;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ReceitaResposta>>> Listar(CancellationToken cancellationToken) =>
        Ok(await _receitaService.ListarAsync(cancellationToken));

    [HttpPost]
    [ProducesResponseType(typeof(ReceitaResposta), StatusCodes.Status201Created)]
    public async Task<ActionResult<ReceitaResposta>> Criar([FromBody] CriarReceitaRequisicao request, CancellationToken cancellationToken) =>
        Criado(await _receitaService.CriarAsync(request, cancellationToken));

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ReceitaResposta>> Atualizar(Guid id, [FromBody] AtualizarReceitaRequisicao request, CancellationToken cancellationToken) =>
        Ok(await _receitaService.AtualizarAsync(id, request, cancellationToken));

    [HttpPost("{id:guid}/concluir")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Concluir(Guid id, CancellationToken cancellationToken)
    {
        await _receitaService.ConcluirAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/cancelar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Cancelar(Guid id, CancellationToken cancellationToken)
    {
        await _receitaService.CancelarAsync(id, cancellationToken);
        return NoContent();
    }
}

[Route("api/receitas-recorrentes")]
public class ReceitasRecorrentesController : ApiControllerAutenticadoBase
{
    private readonly IReceitaRecorrenteService _service;

    public ReceitasRecorrentesController(IReceitaRecorrenteService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ReceitaRecorrenteResposta>>> Listar(CancellationToken cancellationToken) =>
        Ok(await _service.ListarAsync(cancellationToken));

    [HttpPost]
    [ProducesResponseType(typeof(ReceitaRecorrenteResposta), StatusCodes.Status201Created)]
    public async Task<ActionResult<ReceitaRecorrenteResposta>> Criar([FromBody] CriarReceitaRecorrenteRequisicao request, CancellationToken cancellationToken) =>
        Criado(await _service.CriarAsync(request, cancellationToken));

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ReceitaRecorrenteResposta>> Atualizar(Guid id, [FromBody] AtualizarReceitaRecorrenteRequisicao request, CancellationToken cancellationToken) =>
        Ok(await _service.AtualizarAsync(id, request, cancellationToken));

    [HttpPost("{id:guid}/desativar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Desativar(Guid id, CancellationToken cancellationToken)
    {
        await _service.DesativarAsync(id, cancellationToken);
        return NoContent();
    }
}
