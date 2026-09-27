using Financeiro.Domain;

namespace Financeiro.Domain.Tests;

public class DataReferenciaProjecaoTests
{
    [Fact]
    public void Hoje_UsaFusoSaoPaulo_NaoUtcBruto()
    {
        // 2026-10-22 02:30 UTC → ainda 21/10 em São Paulo (UTC-3).
        var utc = new DateTimeOffset(2026, 10, 22, 2, 30, 0, TimeSpan.Zero);

        var hoje = DataReferenciaProjecao.Hoje(utc);

        Assert.Equal(new DateOnly(2026, 10, 21), hoje);
        Assert.Equal("America/Sao_Paulo", DataReferenciaProjecao.TimeZoneId);
    }

    [Fact]
    public void Hoje_AposMeiaNoiteEmSaoPaulo_AvancaODia()
    {
        // 2026-10-22 03:00 UTC → 00:00 em São Paulo.
        var utc = new DateTimeOffset(2026, 10, 22, 3, 0, 0, TimeSpan.Zero);

        Assert.Equal(new DateOnly(2026, 10, 22), DataReferenciaProjecao.Hoje(utc));
    }
}
