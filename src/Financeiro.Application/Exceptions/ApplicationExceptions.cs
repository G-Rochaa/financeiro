namespace Financeiro.Application.Exceptions;

public class ApplicationException : Exception
{
    public ApplicationException(string message) : base(message) { }
}

public class NotFoundException : ApplicationException
{
    public NotFoundException(string message) : base(message) { }
}

public class ConflictException : ApplicationException
{
    public ConflictException(string message) : base(message) { }
}

public class UnauthorizedApplicationException : ApplicationException
{
    public UnauthorizedApplicationException(string message) : base(message) { }
}
