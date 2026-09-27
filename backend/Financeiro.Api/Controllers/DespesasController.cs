using Financeiro.Application.DTOs.Despesas;
using Financeiro.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Financeiro.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/despesas")]
public class DespesasController : ControllerBase
{
    private readonly IDespesaService _despesaService;

    public DespesasController(IDespesaService service) => _despesaService = service;

    [HttpGet]
    public Task<IReadOnlyList<DespesaResponse>> Listar(CancellationToken cancellationToken) =>
        _despesaService.ListarAsync(cancellationToken);

    [HttpPost]
    public Task<DespesaResponse> Criar([FromBody] CriarDespesaRequest request, CancellationToken cancellationToken) =>
        _despesaService.CriarAsync(request, cancellationToken);

    [HttpPut("{id:guid}")]
    public Task<DespesaResponse> Atualizar(Guid id, [FromBody] AtualizarDespesaRequest request, CancellationToken cancellationToken) =>
        _despesaService.AtualizarAsync(id, request, cancellationToken);

    [HttpPost("{id:guid}/concluir")]
    public Task Concluir(Guid id, CancellationToken cancellationToken) =>
        _despesaService.ConcluirAsync(id, cancellationToken);

    [HttpPost("{id:guid}/cancelar")]
    public Task Cancelar(Guid id, CancellationToken cancellationToken) =>
        _despesaService.CancelarAsync(id, cancellationToken);
}

[ApiController]
[Authorize]
[Route("api/despesas-recorrentes")]
public class DespesasRecorrentesController : ControllerBase
{
    private readonly IDespesaRecorrenteService _service;

    public DespesasRecorrentesController(IDespesaRecorrenteService service) => _service = service;

    [HttpGet]
    public Task<IReadOnlyList<DespesaRecorrenteResponse>> Listar(CancellationToken cancellationToken) =>
        _service.ListarAsync(cancellationToken);

    [HttpPost]
    public Task<DespesaRecorrenteResponse> Criar([FromBody] CriarDespesaRecorrenteRequest request, CancellationToken cancellationToken) =>
        _service.CriarAsync(request, cancellationToken);

    [HttpPut("{id:guid}")]
    public Task<DespesaRecorrenteResponse> Atualizar(Guid id, [FromBody] AtualizarDespesaRecorrenteRequest request, CancellationToken cancellationToken) =>
        _service.AtualizarAsync(id, request, cancellationToken);

    [HttpPost("{id:guid}/desativar")]
    public Task Desativar(Guid id, CancellationToken cancellationToken) =>
        _service.DesativarAsync(id, cancellationToken);
}
