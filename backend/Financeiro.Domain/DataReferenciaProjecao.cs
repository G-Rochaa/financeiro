namespace Financeiro.Domain;

/// <summary>
/// Data civil usada como "hoje" na projeção e no corte de eventos futuros.
/// Fuso documentado: <c>America/Sao_Paulo</c> (calendário do usuário).
/// Instantes em UTC são convertidos para esse fuso antes de extrair a data.
/// </summary>
public static class DataReferenciaProjecao
{
    public const string TimeZoneId = "America/Sao_Paulo";

    private static readonly Lazy<TimeZoneInfo> Fuso = new(ResolveFuso);

    /// <summary>
    /// Retorna a data de hoje no fuso <see cref="TimeZoneId"/>.
    /// </summary>
    public static DateOnly Hoje() => Hoje(DateTimeOffset.UtcNow);

    /// <summary>
    /// Converte um instante UTC para a data civil no fuso da projeção.
    /// Útil em testes e para injetar um "agora" determinístico.
    /// </summary>
    public static DateOnly Hoje(DateTimeOffset utcAgora)
    {
        var local = TimeZoneInfo.ConvertTimeFromUtc(utcAgora.UtcDateTime, Fuso.Value);
        return DateOnly.FromDateTime(local);
    }

    private static TimeZoneInfo ResolveFuso()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(TimeZoneId);
        }
        catch (TimeZoneNotFoundException)
        {
            // Fallback Windows (mesmo offset/regras práticas para o MVP).
            return TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");
        }
    }
}
