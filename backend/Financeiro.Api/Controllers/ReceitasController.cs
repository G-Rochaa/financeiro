using Financeiro.Application.DTOs.Receitas;
using Financeiro.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Financeiro.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/receitas")]
public class ReceitasController : ControllerBase
{
    private readonly IReceitaService _receitaService;

    public ReceitasController(IReceitaService service) => _receitaService = service;

    [HttpGet]
    public Task<IReadOnlyList<ReceitaResponse>> Listar(CancellationToken cancellationToken) =>
        _receitaService.ListarAsync(cancellationToken);

    [HttpPost]
    public Task<ReceitaResponse> Criar([FromBody] CriarReceitaRequest request, CancellationToken cancellationToken) =>
        _receitaService.CriarAsync(request, cancellationToken);

    [HttpPut("{id:guid}")]
    public Task<ReceitaResponse> Atualizar(Guid id, [FromBody] AtualizarReceitaRequest request, CancellationToken cancellationToken) =>
        _receitaService.AtualizarAsync(id, request, cancellationToken);

    [HttpPost("{id:guid}/concluir")]
    public Task Concluir(Guid id, CancellationToken cancellationToken) =>
        _receitaService.ConcluirAsync(id, cancellationToken);

    [HttpPost("{id:guid}/cancelar")]
    public Task Cancelar(Guid id, CancellationToken cancellationToken) =>
        _receitaService.CancelarAsync(id, cancellationToken);
}

[ApiController]
[Authorize]
[Route("api/receitas-recorrentes")]
public class ReceitasRecorrentesController : ControllerBase
{
    private readonly IReceitaRecorrenteService _service;

    public ReceitasRecorrentesController(IReceitaRecorrenteService service) => _service = service;

    [HttpGet]
    public Task<IReadOnlyList<ReceitaRecorrenteResponse>> Listar(CancellationToken cancellationToken) =>
        _service.ListarAsync(cancellationToken);

    [HttpPost]
    public Task<ReceitaRecorrenteResponse> Criar([FromBody] CriarReceitaRecorrenteRequest request, CancellationToken cancellationToken) =>
        _service.CriarAsync(request, cancellationToken);

    [HttpPut("{id:guid}")]
    public Task<ReceitaRecorrenteResponse> Atualizar(Guid id, [FromBody] AtualizarReceitaRecorrenteRequest request, CancellationToken cancellationToken) =>
        _service.AtualizarAsync(id, request, cancellationToken);

    [HttpPost("{id:guid}/desativar")]
    public Task Desativar(Guid id, CancellationToken cancellationToken) =>
        _service.DesativarAsync(id, cancellationToken);
}
