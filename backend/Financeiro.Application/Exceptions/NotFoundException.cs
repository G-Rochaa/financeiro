using Financeiro.Domain.Exceptions;

namespace Financeiro.Application.Exceptions;

public class NotFoundException : AplicacaoException
{
    public NotFoundException(string message) : base(message, CodigosErro.NaoEncontrado) { }
}
