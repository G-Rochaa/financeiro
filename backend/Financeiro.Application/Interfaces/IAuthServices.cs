namespace Financeiro.Application.Interfaces;

public interface ITokenService
{
    string GerarToken(Guid usuarioId, string email, string nome);
}

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verificar(string password, string hash);
}

public interface ICurrentUserService
{
    Guid UsuarioId { get; }
}
