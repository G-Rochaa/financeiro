# Plano de refatoração do backend

Regras: sem testes unitários por enquanto. Uma fase por chat, build ao final (`dotnet build`), commit por fase.
Referência de negócio: `Regras_de_Negocio_MVP_Financeiro.md`.

## Decisões tomadas
- [x] Manter concluir/cancelar/atrasados (o §14 do doc foi ajustado).
- [x] Formato de erro: `{ message, codigo, erros }` (Angular lê `error.error.message`; ProblemDetails não usado).
- [x] Sufixo dos DTOs: `Requisicao` / `Resposta` (Fase 5).
- [x] `Ativa` mantida em `StatusItem` e nas recorrências (já em português; troca para `Ativo` quebraria o JSON do Angular).

## Fase 1 — Segurança
- [x] Validação de entrada nos DTOs (DataAnnotations: tamanhos, Range, e-mail, senha 8–72)
- [x] Limites: `meses` 1–60, `NumeroParcelas` 1–120, valores com teto
- [x] Rate limiting em `/api/auth/*`
- [x] Chave JWT obrigatória, >= 32 chars, sem placeholder (falha na subida)
- [x] Login em tempo constante (hash fictício quando usuário não existe)
- [x] `Migrate()` automático só em Development (ou flag `Database:MigrarAoIniciar`)
- [x] HTTPS redirection + HSTS, `AllowedHosts` configurável
- [x] Headers de segurança básicos
- [x] CORS antes do middleware de exceção
- [x] E-mail duplicado concorrente -> 409 (unique violation)
- [x] `RowVersion` em `PerfilFinanceiro` + 409 em conflito de concorrência
- [ ] Revisar manualmente: `appsettings.Development.json` fora do git e chave nunca commitada
- [ ] Futuro: query filter global por `UsuarioId`, refresh token / revogação

## Fase 2 — Erros e retornos (feita)
Decisão adotada: manter o contrato `{ message }` (o Angular lê `error.error.message`) e acrescentar `codigo` e `erros` (por campo). ProblemDetails não foi usado para não quebrar o front.
- [x] `DominioException` (+ `CodigosErro`) no lugar de `ArgumentException`/`InvalidOperationException` no domínio
- [x] Sem `(Parameter 'x')` nas mensagens; moeda formatada em pt-BR
- [x] Middleware próprio (`TratamentoDeExcecaoMiddleware`): 4xx em LogWarning, 5xx em LogError; `ArgumentException` solta agora é 500 (bug, não erro do usuário)
- [x] Validação de DTO no mesmo formato (`VALIDACAO` + `erros`); rate limit com `codigo`
- [x] `ApplicationException` própria renomeada para `AplicacaoException` (com `Codigo`)
- [x] Removidos os `try/catch` dos services
- [x] Controllers: rota explícita, `ActionResult<T>`, 201 nos POST de criação, 204 nos comandos, `ProducesResponseType`, base `ApiControllerBase`
- [x] `Tipo` da movimentação como enum (JSON string, inteiros rejeitados)
- [x] `AuthController.Me` usa `IUsuarioAtualService`
- [ ] Pendente: `Location` nos 201 (só Aportes tem GET por id); enums tipados nas *respostas* (`Status`, `Origem`...) — mexe no contrato do front

## Fase 3 — Bugs de regra
- [x] Parcelamento vs §4.3 (`DataPrimeiraParcela` opcional)
- [x] Dashboard: critérios de data coerentes e respeitar DataInicio/DataFim
- [x] Permitir limpar meta da reserva (`null`)
- [x] Validar transições de status (concluir despesa cancelada)

## Fase 4 — Arquitetura (feita)
- [x] `IUnitOfWork`, `AsNoTracking`, `ProjecaoContextBuilder` na Application
- [x] `ProjecaoService` / `DashboardService` / `SimulacaoService`
- [x] `IRelogio` + `AuditoriaCriacaoInterceptor` para `CriadoEm`
- [x] Um tipo por arquivo; `AporteRecorrenteConfiguration` + migrations
- [x] `DataPrimeiraParcela` opcional (backend + front)

## Fase 5 — Nomes em português (feita)
- [x] `PasswordHash`→`SenhaHash` (+ migration `RenomearSenhaHash`)
- [x] `EntityBase`→`EntidadeBase`
- [x] `Map`→`Mapear`; `ProjecaoMapper`→`MapeadorProjecao` (`MapearParaResposta`)
- [x] `ICurrentUserService`/`CurrentUserService`→`IUsuarioAtualService`/`UsuarioAtualService`
- [x] `IPasswordHasher`→`IHasheadorSenha`; `BcryptPasswordHasher`→`HasheadorSenhaBcrypt` (`Hashear`)
- [x] `ITokenService`/`JwtTokenService`→`IServicoToken`/`ServicoTokenJwt`
- [x] Variáveis EN em auth: `chave`, `credenciais`, `declaracoes`, `valorIdentificador`, `horasExpiracao`
- [x] DTOs: `Request`/`Response`→`Requisicao`/`Resposta` (contrato JSON inalterado)
- [x] `Ativa` padronizada (mantida; ver decisão acima)

## Depois
- [ ] Mesma análise no frontend Angular (além do que já entrou na Fase 4)
- [ ] Testes (quando você quiser)
- [ ] Pendências da Fase 2 que mexem no contrato do front (`Location`, enums tipados nas respostas)
