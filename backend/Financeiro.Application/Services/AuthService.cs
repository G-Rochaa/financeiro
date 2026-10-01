using Financeiro.Application.DTOs.Auth;
using Financeiro.Application.Exceptions;
using Financeiro.Application.Interfaces;
using Financeiro.Domain;
using Financeiro.Domain.Entities;
using Financeiro.Domain.Repositories;

namespace Financeiro.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IPerfilFinanceiroRepository _perfilRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IHasheadorSenha _hasheadorSenha;
    private readonly IServicoToken _servicoToken;
    private readonly IRelogio _relogio;

    public AuthService(
        IUsuarioRepository usuarioRepository,
        IPerfilFinanceiroRepository perfilRepository,
        IUnitOfWork unitOfWork,
        IHasheadorSenha hasheadorSenha,
        IServicoToken servicoToken,
        IRelogio relogio)
    {
        _usuarioRepository = usuarioRepository;
        _perfilRepository = perfilRepository;
        _unitOfWork = unitOfWork;
        _hasheadorSenha = hasheadorSenha;
        _servicoToken = servicoToken;
        _relogio = relogio;
    }

    public async Task<AuthResposta> RegistrarAsync(RegistrarRequisicao request, CancellationToken cancellationToken = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (await _usuarioRepository.ObterPorEmailAsync(email, cancellationToken) is not null)
            throw new ConflictException("Email já cadastrado.");

        var usuario = Usuario.Criar(request.Nome, email, _hasheadorSenha.Hashear(request.Senha));
        await _usuarioRepository.AdicionarAsync(usuario, cancellationToken);

        var perfil = PerfilFinanceiro.Criar(usuario.Id, saldoDisponivel: 0, utcAgora: _relogio.UtcAgora.UtcDateTime);
        await _perfilRepository.AdicionarAsync(perfil, cancellationToken);
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);

        var token = _servicoToken.GerarToken(usuario.Id, usuario.Email, usuario.Nome);
        return new AuthResposta(token, usuario.Id, usuario.Nome, usuario.Email);
    }

    public async Task<AuthResposta> LoginAsync(LoginRequisicao request, CancellationToken cancellationToken = default)
    {
        var usuario = await _usuarioRepository.ObterPorEmailAsync(request.Email.Trim().ToLowerInvariant(), cancellationToken);

        if (usuario is null)
        {
            _hasheadorSenha.SimularVerificacao(request.Senha);
            throw new UnauthorizedApplicationException("Email ou senha inválidos.");
        }

        if (!_hasheadorSenha.Verificar(request.Senha, usuario.SenhaHash))
            throw new UnauthorizedApplicationException("Email ou senha inválidos.");

        var token = _servicoToken.GerarToken(usuario.Id, usuario.Email, usuario.Nome);
        return new AuthResposta(token, usuario.Id, usuario.Nome, usuario.Email);
    }

    public async Task<UsuarioResposta> ObterUsuarioAtualAsync(Guid usuarioId, CancellationToken cancellationToken = default)
    {
        var usuario = await _usuarioRepository.ObterPorIdAsync(usuarioId, cancellationToken)
            ?? throw new NotFoundException("Usuário não encontrado.");

        return new UsuarioResposta(usuario.Id, usuario.Nome, usuario.Email);
    }
}
