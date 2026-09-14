using Financeiro.Application.DTOs.Receitas;

namespace Financeiro.Application.Interfaces;

public interface IReceitaRecorrenteService
{
    Task<IReadOnlyList<ReceitaRecorrenteResponse>> ListarAsync(CancellationToken cancellationToken = default);
    Task<ReceitaRecorrenteResponse> CriarAsync(CriarReceitaRecorrenteRequest request, CancellationToken cancellationToken = default);
    Task<ReceitaRecorrenteResponse> AtualizarAsync(Guid id, AtualizarReceitaRecorrenteRequest request, CancellationToken cancellationToken = default);
    Task DesativarAsync(Guid id, CancellationToken cancellationToken = default);
}
