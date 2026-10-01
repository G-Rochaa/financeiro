namespace Financeiro.Application.Interfaces;

public interface IHasheadorSenha
{
    string Hashear(string senha);
    bool Verificar(string senha, string hash);

    /// <summary>Gasta o mesmo tempo de uma verificação real (evita enumeração de e-mails por tempo de resposta).</summary>
    void SimularVerificacao(string senha);
}
