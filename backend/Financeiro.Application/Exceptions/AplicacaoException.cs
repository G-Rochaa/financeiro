using Financeiro.Domain.Exceptions;

namespace Financeiro.Application.Exceptions;

/// <summary>Erro esperado da camada de aplicação. A mensagem é segura para ser exibida ao usuário.</summary>
public class AplicacaoException : Exception
{
    public string Codigo { get; }

    public AplicacaoException(string message, string codigo = CodigosErro.RegraDeNegocio) : base(message)
    {
        Codigo = codigo;
    }
}
