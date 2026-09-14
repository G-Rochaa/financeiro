using Financeiro.Application.DTOs.Projecao;
using Financeiro.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Financeiro.Api.Controllers;

[ApiController]
[Authorize]
[Route("api")]
public class ProjecaoController : ControllerBase
{
    private readonly IProjecaoService _service;

    public ProjecaoController(IProjecaoService service) => _service = service;

    [HttpGet("dashboard")]
    public Task<DashboardResponse> ObterDashboard(CancellationToken cancellationToken) =>
        _service.ObterDashboardAsync(cancellationToken);

    [HttpGet("projecao")]
    public Task<ProjecaoResponse> ObterProjecao([FromQuery] int meses = 12, CancellationToken cancellationToken = default) =>
        _service.ObterProjecaoAsync(meses, cancellationToken);

    [HttpPost("simulacoes/compra")]
    public Task<ComparacaoProjecaoResponse> SimularCompra([FromBody] SimularCompraRequest request, CancellationToken cancellationToken) =>
        _service.SimularCompraAsync(request, cancellationToken);
}
