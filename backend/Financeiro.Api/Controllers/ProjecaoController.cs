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
    private readonly IDashboardService _dashboardService;
    private readonly ISimulacaoService _simulacaoService;

    public ProjecaoController(
        IProjecaoService projecaoService,
        IDashboardService dashboardService,
        ISimulacaoService simulacaoService)
    {
        _projecaoService = projecaoService;
        _dashboardService = dashboardService;
        _simulacaoService = simulacaoService;
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardResponse>> ObterDashboard(CancellationToken cancellationToken) =>
        Ok(await _dashboardService.ObterDashboardAsync(cancellationToken));

    [HttpGet("projecao")]
    public async Task<ActionResult<ProjecaoResponse>> ObterProjecao(
        [FromQuery, Range(LimitesEntrada.MesesProjecaoMinimo, LimitesEntrada.MesesProjecaoMaximo, ErrorMessage = "Meses deve estar entre {1} e {2}.")] int meses = 12,
        CancellationToken cancellationToken = default) =>
        Ok(await _projecaoService.ObterProjecaoAsync(meses, cancellationToken));

    [HttpPost("simulacoes/compra")]
    public async Task<ActionResult<ComparacaoProjecaoResponse>> SimularCompra([FromBody] SimularCompraRequest request, CancellationToken cancellationToken) =>
        Ok(await _simulacaoService.SimularCompraAsync(request, cancellationToken));
}
