using Financeiro.Domain.ValueObjects;

namespace Financeiro.Domain.Projecao;

public interface IMotorProjecaoFinanceira
{
    ProjecaoFinanceira Projetar(ContextoProjecao contexto);
    ComparacaoProjecao Comparar(ContextoProjecao contextoAtual, ContextoProjecao contextoSimulado);
}
