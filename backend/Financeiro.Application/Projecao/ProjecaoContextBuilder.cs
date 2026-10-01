using Financeiro.Application.Exceptions;
using Financeiro.Application.Interfaces;
using Financeiro.Domain.Repositories;
using Financeiro.Domain.Projecao;
using Financeiro.Domain.ValueObjects;

namespace Financeiro.Application.Projecao;

public class ProjecaoContextBuilder : IProjecaoContextBuilder
{
    private readonly IPerfilFinanceiroRepository _perfilRepository;
    private readonly IReceitaRepository _receitaRepository;
    private readonly IReceitaRecorrenteRepository _receitaRecorrenteRepository;
    private readonly IDespesaRepository _despesaRepository;
    private readonly IDespesaRecorrenteRepository _despesaRecorrenteRepository;
    private readonly IParcelamentoRepository _parcelamentoRepository;
    private readonly IAporteRecorrenteRepository _aporteRecorrenteRepository;

    public ProjecaoContextBuilder(
        IPerfilFinanceiroRepository perfilRepository,
        IReceitaRepository receitaRepository,
        IReceitaRecorrenteRepository receitaRecorrenteRepository,
        IDespesaRepository despesaRepository,
        IDespesaRecorrenteRepository despesaRecorrenteRepository,
        IParcelamentoRepository parcelamentoRepository,
        IAporteRecorrenteRepository aporteRecorrenteRepository)
    {
        _perfilRepository = perfilRepository;
        _receitaRepository = receitaRepository;
        _receitaRecorrenteRepository = receitaRecorrenteRepository;
        _despesaRepository = despesaRepository;
        _despesaRecorrenteRepository = despesaRecorrenteRepository;
        _parcelamentoRepository = parcelamentoRepository;
        _aporteRecorrenteRepository = aporteRecorrenteRepository;
    }

    public async Task<ResultadoMontagemProjecao> MontarAsync(
        Guid usuarioId,
        DateOnly dataReferencia,
        MesReferencia mesInicial,
        int quantidadeMeses,
        IReadOnlyList<FluxoCaixa>? fluxosExtras = null,
        CancellationToken cancellationToken = default)
    {
        var perfil = await _perfilRepository.ObterPorUsuarioAsync(usuarioId, cancellationToken)
            ?? throw new NotFoundException("Perfil financeiro não encontrado.");

        var receitas = await _receitaRepository.ListarAtivasFuturasAsync(usuarioId, dataReferencia, cancellationToken);
        var receitasRecorrentes = await _receitaRecorrenteRepository.ListarAtivasAsync(usuarioId, cancellationToken);
        var despesas = await _despesaRepository.ListarAtivasFuturasAsync(usuarioId, dataReferencia, cancellationToken);
        var despesasRecorrentes = await _despesaRecorrenteRepository.ListarAtivasAsync(usuarioId, cancellationToken);
        var parcelamentos = await _parcelamentoRepository.ListarPorUsuarioAsync(usuarioId, cancellationToken);
        var aportesRecorrentes = await _aporteRecorrenteRepository.ListarAtivosPorUsuarioAsync(usuarioId, cancellationToken);

        var fluxos = ExpansorFluxosCaixa.Expandir(
            dataReferencia,
            mesInicial,
            quantidadeMeses,
            receitas,
            receitasRecorrentes,
            despesas,
            despesasRecorrentes,
            parcelamentos,
            aportesRecorrentes,
            fluxosExtras);

        var contexto = new ContextoProjecao(
            perfil.SaldoDisponivel,
            perfil.Reserva.ValorAtual,
            perfil.SaldoMinimoDesejado,
            mesInicial,
            quantidadeMeses,
            fluxos);

        return new ResultadoMontagemProjecao
        {
            Contexto = contexto,
            Perfil = perfil,
            ReceitasRecorrentes = receitasRecorrentes,
            DespesasRecorrentes = despesasRecorrentes,
            Parcelamentos = parcelamentos
        };
    }
}
