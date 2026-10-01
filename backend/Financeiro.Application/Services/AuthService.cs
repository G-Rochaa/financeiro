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
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IRelogio _relogio;

    public AuthService(
        IUsuarioRepository usuarioRepository,
        IPerfilFinanceiroRepository perfilRepository,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IRelogio relogio)
    {
        _usuarioRepository = usuarioRepository;
        _perfilRepository = perfilRepository;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _relogio = relogio;
    }

    public async Task<AuthResponse> RegistrarAsync(RegistrarRequest request, CancellationToken cancellationToken = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (await _usuarioRepository.ObterPorEmailAsync(email, cancellationToken) is not null)
            throw new ConflictException("Email já cadastrado.");

        var usuario = Usuario.Criar(request.Nome, email, _passwordHasher.Hash(request.Senha));
        await _usuarioRepository.AdicionarAsync(usuario, cancellationToken);

        var perfil = PerfilFinanceiro.Criar(usuario.Id, saldoDisponivel: 0, utcAgora: _relogio.UtcAgora.UtcDateTime);
        await _perfilRepository.AdicionarAsync(perfil, cancellationToken);
        await _unitOfWork.SalvarAlteracoesAsync(cancellationToken);

        var token = _tokenService.GerarToken(usuario.Id, usuario.Email, usuario.Nome);
        return new AuthResponse(token, usuario.Id, usuario.Nome, usuario.Email);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var usuario = await _usuarioRepository.ObterPorEmailAsync(request.Email.Trim().ToLowerInvariant(), cancellationToken);

        if (usuario is null)
        {
            _passwordHasher.SimularVerificacao(request.Senha);
            throw new UnauthorizedApplicationException("Email ou senha inválidos.");
        }

        if (!_passwordHasher.Verificar(request.Senha, usuario.PasswordHash))
            throw new UnauthorizedApplicationException("Email ou senha inválidos.");

        var token = _tokenService.GerarToken(usuario.Id, usuario.Email, usuario.Nome);
        return new AuthResponse(token, usuario.Id, usuario.Nome, usuario.Email);
    }

    public async Task<UsuarioResponse> ObterUsuarioAtualAsync(Guid usuarioId, CancellationToken cancellationToken = default)
    {
        var usuario = await _usuarioRepository.ObterPorIdAsync(usuarioId, cancellationToken)
            ?? throw new NotFoundException("Usuário não encontrado.");

        return new UsuarioResponse(usuario.Id, usuario.Nome, usuario.Email);
    }
}
