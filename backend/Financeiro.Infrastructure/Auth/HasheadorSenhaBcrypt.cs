using Financeiro.Application.Interfaces;

namespace Financeiro.Infrastructure.Auth;

public class HasheadorSenhaBcrypt : IHasheadorSenha
{
    public string Hashear(string senha) => BCrypt.Net.BCrypt.HashPassword(senha);

    private static readonly string HashFicticio = BCrypt.Net.BCrypt.HashPassword("hash-ficticio-para-tempo-constante");

    public bool Verificar(string senha, string hash) => BCrypt.Net.BCrypt.Verify(senha, hash);

    public void SimularVerificacao(string senha) => BCrypt.Net.BCrypt.Verify(senha, HashFicticio);
}
