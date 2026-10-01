using System.ComponentModel.DataAnnotations;

namespace Financeiro.Application.DTOs.Auth;

public record RegistrarRequisicao(
    [Required(ErrorMessage = "Nome é obrigatório.")]
    [StringLength(LimitesEntrada.NomeMaximo, ErrorMessage = "Nome deve ter no máximo {1} caracteres.")]
    string Nome,
    [Required(ErrorMessage = "Email é obrigatório.")]
    [EmailAddress(ErrorMessage = "Email inválido.")]
    [StringLength(LimitesEntrada.EmailMaximo, ErrorMessage = "Email deve ter no máximo {1} caracteres.")]
    string Email,
    [Required(ErrorMessage = "Senha é obrigatória.")]
    [StringLength(LimitesEntrada.SenhaMaximo, MinimumLength = LimitesEntrada.SenhaMinimo,
        ErrorMessage = "Senha deve ter entre {2} e {1} caracteres.")]
    string Senha);

public record LoginRequisicao(
    [Required(ErrorMessage = "Email é obrigatório.")]
    [StringLength(LimitesEntrada.EmailMaximo, ErrorMessage = "Email inválido.")]
    string Email,
    [Required(ErrorMessage = "Senha é obrigatória.")]
    [StringLength(LimitesEntrada.SenhaMaximo, ErrorMessage = "Senha inválida.")]
    string Senha);

public record AuthResposta(string Token, Guid UsuarioId, string Nome, string Email);
public record UsuarioResposta(Guid Id, string Nome, string Email);
