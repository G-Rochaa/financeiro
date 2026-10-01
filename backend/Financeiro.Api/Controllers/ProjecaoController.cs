using System.ComponentModel.DataAnnotations;
using Financeiro.Application.DTOs;
using Financeiro.Application.DTOs.Projecao;
using Financeiro.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Financeiro.Api.Controllers;

[Route("api")]
public class ProjecaoController : ApiControllerAutenticadoBase
{
    private readonly IProjecaoService _projecaoService;

    public ProjecaoController(IProjecaoService service) => _projecaoService = service;

    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardResponse>> ObterDashboard(CancellationToken cancellationToken) =>
        Ok(await _projecaoService.ObterDashboardAsync(cancellationToken));

    [HttpGet("projecao")]
    public async Task<ActionResult<ProjecaoResponse>> ObterProjecao(
        [FromQuery, Range(LimitesEntrada.MesesProjecaoMinimo, LimitesEntrada.MesesProjecaoMaximo, ErrorMessage = "Meses deve estar entre {1} e {2}.")] int meses = 12,
        CancellationToken cancellationToken = default) =>
        Ok(await _projecaoService.ObterProjecaoAsync(meses, cancellationToken));

    [HttpPost("simulacoes/compra")]
    public async Task<ActionResult<ComparacaoProjecaoResponse>> SimularCompra([FromBody] SimularCompraRequest request, CancellationToken cancellationToken) =>
        Ok(await _projecaoService.SimularCompraAsync(request, cancellationToken));
}
