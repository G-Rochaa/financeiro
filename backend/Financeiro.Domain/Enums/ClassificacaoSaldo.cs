namespace Financeiro.Domain.Enums;

public enum ClassificacaoSaldo
{
    SobraAlta = 1,
    Saudavel = 2,
    Apertado = 3,
    /// <summary>Abaixo do piso da conta (não do balde da reserva).</summary>
    AbaixoSaldoMinimo = 4
}
