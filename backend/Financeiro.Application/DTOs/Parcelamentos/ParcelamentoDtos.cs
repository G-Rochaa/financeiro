namespace Financeiro.Application.DTOs.Parcelamentos;

public record CriarParcelamentoRequest(
    string Descricao,
    decimal ValorTotal,
    int NumeroParcelas,
    DateOnly DataCompra,
    int DiaVencimentoParcela);

public record ParcelaResponse(int Numero, decimal Valor, DateOnly DataVencimento, string Status);
public record ParcelamentoResponse(
    Guid Id,
    string Descricao,
    decimal ValorTotal,
    int NumeroParcelas,
    DateOnly DataCompra,
    int DiaVencimentoParcela,
    IReadOnlyList<ParcelaResponse> Parcelas);
