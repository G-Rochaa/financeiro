using Financeiro.Domain;

namespace Financeiro.Infrastructure.Services;

public sealed class RelogioSistema : IRelogio
{
    public DateTimeOffset UtcAgora => DateTimeOffset.UtcNow;

    public DateOnly Hoje() => DataReferenciaProjecao.Hoje(UtcAgora);
}
