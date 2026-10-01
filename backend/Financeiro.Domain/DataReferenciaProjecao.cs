namespace Financeiro.Domain;

/// <summary>
/// Conversão de instante UTC para "hoje" civil da projeção (fuso America/Sao_Paulo).
/// Use <see cref="IRelogio"/> para obter o instante atual.
/// </summary>
public static class DataReferenciaProjecao
{
    public const string TimeZoneId = "America/Sao_Paulo";

    private static readonly Lazy<TimeZoneInfo> Fuso = new(ResolverFuso);

    public static DateOnly Hoje(DateTimeOffset utcAgora)
    {
        var local = TimeZoneInfo.ConvertTimeFromUtc(utcAgora.UtcDateTime, Fuso.Value);
        return DateOnly.FromDateTime(local);
    }

    private static TimeZoneInfo ResolverFuso()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(TimeZoneId);
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");
        }
    }
}
