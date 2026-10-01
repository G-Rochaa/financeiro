using Financeiro.Application.Interfaces;

namespace Financeiro.Infrastructure.Auth;

public class BcryptPasswordHasher : IPasswordHasher
{
    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);

    private static readonly string HashFicticio = BCrypt.Net.BCrypt.HashPassword("hash-ficticio-para-tempo-constante");

    public bool Verificar(string password, string hash) => BCrypt.Net.BCrypt.Verify(password, hash);

    public void SimularVerificacao(string password) => BCrypt.Net.BCrypt.Verify(password, HashFicticio);
}
