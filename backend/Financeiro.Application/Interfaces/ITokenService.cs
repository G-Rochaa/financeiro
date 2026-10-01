namespace Financeiro.Application.Interfaces;

public interface ITokenService
{
    string GerarToken(Guid usuarioId, string email, string nome);
}
