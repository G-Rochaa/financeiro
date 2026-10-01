using System.ComponentModel.DataAnnotations;
using Financeiro.Application.DTOs;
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
    private readonly IProjecaoService _projecaoService;

    public ProjecaoController(IProjecaoService service) => _projecaoService = service;

    [HttpGet("dashboard")]
    public Task<DashboardResponse> ObterDashboard(CancellationToken cancellationToken) =>
        _projecaoService.ObterDashboardAsync(cancellationToken);

    [HttpGet("projecao")]
    public Task<ProjecaoResponse> ObterProjecao([FromQuery, Range(LimitesEntrada.MesesProjecaoMinimo, LimitesEntrada.MesesProjecaoMaximo, ErrorMessage = "Meses deve estar entre {1} e {2}.")] int meses = 12, CancellationToken cancellationToken = default) =>
        _projecaoService.ObterProjecaoAsync(meses, cancellationToken);

    [HttpPost("simulacoes/compra")]
    public Task<ComparacaoProjecaoResponse> SimularCompra([FromBody] SimularCompraRequest request, CancellationToken cancellationToken) =>
        _projecaoService.SimularCompraAsync(request, cancellationToken);
}
