using Financeiro.Application.DTOs.Parcelamentos;
using Financeiro.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Financeiro.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/parcelamentos")]
public class ParcelamentosController : ControllerBase
{
    private readonly IParcelamentoService _service;

    public ParcelamentosController(IParcelamentoService service) => _service = service;

    [HttpGet]
    public Task<IReadOnlyList<ParcelamentoResponse>> Listar(CancellationToken cancellationToken) =>
        _service.ListarAsync(cancellationToken);

    [HttpPost]
    public Task<ParcelamentoResponse> Criar([FromBody] CriarParcelamentoRequest request, CancellationToken cancellationToken) =>
        _service.CriarAsync(request, cancellationToken);

    [HttpPost("{id:guid}/parcelas/{numeroParcela:int}/pagar")]
    public Task PagarParcela(Guid id, int numeroParcela, CancellationToken cancellationToken) =>
        _service.PagarParcelaAsync(id, numeroParcela, cancellationToken);

    [HttpPost("{id:guid}/cancelar-futuras")]
    public Task CancelarFuturas(Guid id, CancellationToken cancellationToken) =>
        _service.CancelarParcelasFuturasAsync(id, cancellationToken);
}
