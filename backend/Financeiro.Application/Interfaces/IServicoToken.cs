namespace Financeiro.Application.Interfaces;

public interface IServicoToken
{
    string GerarToken(Guid usuarioId, string email, string nome);
}
