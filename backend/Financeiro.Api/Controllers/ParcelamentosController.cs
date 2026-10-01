using Financeiro.Application.DTOs.Parcelamentos;
using Financeiro.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Financeiro.Api.Controllers;

[Route("api/parcelamentos")]
public class ParcelamentosController : ApiControllerAutenticadoBase
{
    private readonly IParcelamentoService _parcelamentoService;

    public ParcelamentosController(IParcelamentoService service) => _parcelamentoService = service;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ParcelamentoResposta>>> Listar(CancellationToken cancellationToken) =>
        Ok(await _parcelamentoService.ListarAsync(cancellationToken));

    [HttpPost]
    [ProducesResponseType(typeof(ParcelamentoResposta), StatusCodes.Status201Created)]
    public async Task<ActionResult<ParcelamentoResposta>> Criar([FromBody] CriarParcelamentoRequisicao request, CancellationToken cancellationToken) =>
        Criado(await _parcelamentoService.CriarAsync(request, cancellationToken));

    [HttpPost("{id:guid}/parcelas/{numeroParcela:int}/pagar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> PagarParcela(Guid id, int numeroParcela, CancellationToken cancellationToken)
    {
        await _parcelamentoService.PagarParcelaAsync(id, numeroParcela, cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/cancelar-futuras")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> CancelarFuturas(Guid id, CancellationToken cancellationToken)
    {
        await _parcelamentoService.CancelarParcelasFuturasAsync(id, cancellationToken);
        return NoContent();
    }
}
