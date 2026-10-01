using Financeiro.Application.DTOs.Receitas;

namespace Financeiro.Application.Interfaces;

public interface IReceitaRecorrenteService
{
    Task<IReadOnlyList<ReceitaRecorrenteResposta>> ListarAsync(CancellationToken cancellationToken = default);
    Task<ReceitaRecorrenteResposta> CriarAsync(CriarReceitaRecorrenteRequisicao request, CancellationToken cancellationToken = default);
    Task<ReceitaRecorrenteResposta> AtualizarAsync(Guid id, AtualizarReceitaRecorrenteRequisicao request, CancellationToken cancellationToken = default);
    Task DesativarAsync(Guid id, CancellationToken cancellationToken = default);
}
