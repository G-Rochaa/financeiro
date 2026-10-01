namespace Financeiro.Domain.Exceptions;

/// <summary>Violação de regra de negócio do domínio. A mensagem é segura para ser exibida ao usuário.</summary>
public class DominioException : Exception
{
    public string Codigo { get; }

    public DominioException(string mensagem, string codigo = CodigosErro.RegraDeNegocio) : base(mensagem)
    {
        Codigo = codigo;
    }
}

public static class CodigosErro
{
    public const string RegraDeNegocio = "REGRA_DE_NEGOCIO";
    public const string SaldoInsuficiente = "SALDO_INSUFICIENTE";
    public const string ReservaInsuficiente = "RESERVA_INSUFICIENTE";
    public const string Validacao = "VALIDACAO";
    public const string NaoEncontrado = "NAO_ENCONTRADO";
    public const string Conflito = "CONFLITO";
    public const string NaoAutorizado = "NAO_AUTORIZADO";
    public const string ErroInterno = "ERRO_INTERNO";
    public const string MuitasRequisicoes = "MUITAS_REQUISICOES";
}
