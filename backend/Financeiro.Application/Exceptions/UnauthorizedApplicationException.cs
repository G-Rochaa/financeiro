using Financeiro.Domain.Exceptions;

namespace Financeiro.Application.Exceptions;

public class UnauthorizedApplicationException : AplicacaoException
{
    public UnauthorizedApplicationException(string message) : base(message, CodigosErro.NaoAutorizado) { }
}
