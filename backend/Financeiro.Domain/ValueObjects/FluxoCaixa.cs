using Financeiro.Domain.Enums;

namespace Financeiro.Domain.ValueObjects;

public sealed record FluxoCaixa(
    TipoFluxoCaixa Tipo,
    decimal Valor,
    MesReferencia Mes,
    DateOnly DataOcorrencia,
    string Descricao,
    string Origem,
    bool Simulado = false);
