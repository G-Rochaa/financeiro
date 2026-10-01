namespace Financeiro.Application.Interfaces;

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verificar(string password, string hash);

    /// <summary>Gasta o mesmo tempo de uma verificação real (evita enumeração de e-mails por tempo de resposta).</summary>
    void SimularVerificacao(string password);
}
