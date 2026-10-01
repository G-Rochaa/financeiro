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

public class NotFoundException : AplicacaoException
{
    public NotFoundException(string message) : base(message, CodigosErro.NaoEncontrado) { }
}

public class ConflictException : AplicacaoException
{
    public ConflictException(string message) : base(message, CodigosErro.Conflito) { }
}

public class UnauthorizedApplicationException : AplicacaoException
{
    public UnauthorizedApplicationException(string message) : base(message, CodigosErro.NaoAutorizado) { }
}
