namespace Financeiro.Domain;

/// <summary>
/// "Hoje" civil da projeção (corte de eventos futuros). Fuso: <c>America/Sao_Paulo</c>.
/// </summary>
public static class DataReferenciaProjecao
{
    public const string TimeZoneId = "America/Sao_Paulo";

    private static readonly Lazy<TimeZoneInfo> Fuso = new(ResolveFuso);

    public static DateOnly Hoje() => Hoje(DateTimeOffset.UtcNow);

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
            // Windows: mesmo fuso civil do MVP.
            return TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");
        }
    }
}
