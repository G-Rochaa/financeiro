using Financeiro.Application.DTOs.Perfil;
using Financeiro.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Financeiro.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/perfil-financeiro")]
public class PerfilFinanceiroController : ControllerBase
{
    private readonly IPerfilFinanceiroService _perfilFinanceiroService;

    public PerfilFinanceiroController(IPerfilFinanceiroService service) => _perfilFinanceiroService = service;

    [HttpGet]
    public Task<PerfilFinanceiroResponse> Obter(CancellationToken cancellationToken) =>
        _perfilFinanceiroService.ObterAsync(cancellationToken);

    [HttpPut]
    public Task<PerfilFinanceiroResponse> Atualizar([FromBody] AtualizarPerfilRequest request, CancellationToken cancellationToken) =>
        _perfilFinanceiroService.AtualizarAsync(request, cancellationToken);

    [HttpGet("reserva/movimentacoes")]
    public Task<IReadOnlyList<MovimentacaoReservaResponse>> ListarMovimentacoes(CancellationToken cancellationToken) =>
        _perfilFinanceiroService.ListarMovimentacoesReservaAsync(cancellationToken);

    [HttpPost("reserva/movimentacoes")]
    public Task<MovimentacaoReservaResponse> RegistrarMovimentacao(
        [FromBody] RegistrarMovimentacaoReservaRequest request,
        CancellationToken cancellationToken) =>
        _perfilFinanceiroService.RegistrarMovimentacaoReservaAsync(request, cancellationToken);
}
