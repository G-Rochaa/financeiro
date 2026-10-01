using Financeiro.Domain.Exceptions;

namespace Financeiro.Application.Exceptions;

public class ConflictException : AplicacaoException
{
    public ConflictException(string message) : base(message, CodigosErro.Conflito) { }
}
