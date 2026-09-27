namespace Financeiro.Domain.Enums;

public enum ClassificacaoSaldo
{
    SobraAlta = 1,
    Saudavel = 2,
    Apertado = 3,
    /// <summary>Saldo da conta abaixo do piso (SaldoMinimoDesejado) — não se refere ao balde da reserva.</summary>
    AbaixoSaldoMinimo = 4
}
