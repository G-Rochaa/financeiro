namespace Financeiro.Domain.Entities;

public class Usuario
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Nome { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;

    /// <summary>Preenchido na persistência via <c>IRelogio</c> (interceptor).</summary>
    public DateTime CriadoEm { get; private set; }

    private Usuario() { }

    public static Usuario Criar(string nome, string email, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new DominioException("Nome é obrigatório.");

        if (string.IsNullOrWhiteSpace(email))
            throw new DominioException("Email é obrigatório.");

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DominioException("PasswordHash é obrigatório.");

        return new Usuario
        {
            Nome = nome.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            PasswordHash = passwordHash
        };
    }
}
