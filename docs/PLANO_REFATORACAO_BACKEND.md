# Plano de refatoração do backend

Regras: sem testes unitários por enquanto. Uma fase por chat, build ao final (`dotnet build`), commit por fase.
Referência de negócio: `Regras_de_Negocio_MVP_Financeiro.md`.

## Decisões tomadas
- [x] Manter concluir/cancelar/atrasados (o §14 do doc foi ajustado).
- [x] Formato de erro: `{ message, codigo, erros }` (Angular lê `error.error.message`; ProblemDetails não usado).
- [ ] Sufixo dos DTOs: `Request/Response` ou `Requisicao/Resposta`? (adiado à Fase 5)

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
- [ ] Aplicar a migration `AddVersaoLinhaPerfilFinanceiro` (`dotnet ef database update`; reiniciar a API) — Development aplica sozinho ao subir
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
- [x] `AuthController.Me` usa `ICurrentUserService`
- [ ] Pendente: `Location` nos 201 (só Aportes tem GET por id); enums tipados nas *respostas* (`Status`, `Origem`...) — mexe no contrato do front

## Fase 3 — Bugs de regra
- [x] Parcelamento vs §4.3 (data da primeira parcela / valor da parcela) — **proposta aberta**: ver pendência abaixo
- [x] Dashboard: critérios de data coerentes e respeitar DataInicio/DataFim
- [x] Permitir limpar meta da reserva (`null`)
- [x] Validar transições de status (concluir despesa cancelada)

## Fase 4 — Arquitetura (feita neste chat)
- [x] `IUnitOfWork` (parar de salvar via repositório alheio; aporte/retirada + movimentação no mesmo `SaveChanges`)
- [x] `AsNoTracking` nas leituras (listagens / contagens / projeção); `ObterPorId` / perfil mantém tracking para mutação
- [x] Removido `ContinueWith` dos repositórios
- [x] `ProjecaoContextBuilder` movido para Application (`MontarAsync` devolve perfil + listas + contexto)
- [x] Dividido: `ProjecaoService` / `DashboardService` / `SimulacaoService` (sem consultas duplicadas no dashboard)
- [x] `IRelogio` (+ `RelogioSistema`); `DataReferenciaProjecao.Hoje(DateTimeOffset)` puro; timestamps de perfil via relógio
- [x] Um tipo por arquivo (configs EF, repositórios, exceptions, interfaces de auth); middleware já estava fora do `Program.cs`
- [x] `AporteRecorrenteConfiguration` (precisão `Valor`, MaxLength, `Frequencia` como string) + migration `ConfigurarAporteRecorrente`
- [ ] **Pendência §4.3:** propor `DataPrimeiraParcela` opcional na requisição (manter formato atual) — **aguardar OK antes de mexer no front**
- [ ] Aplicar migration `ConfigurarAporteRecorrente` (Development aplica ao subir)
- [ ] `EntityBase.CriadoEm` / `Usuario.CriadoEm` ainda usam `DateTime.UtcNow` (metadado de persistência; alinhar na Fase 5 se quiser)

## Fase 5 — Nomes em português (por último)
- [ ] `PasswordHash`->`SenhaHash`, `Map`->`Mapear`, `CurrentUser`->`UsuarioAtual`, `EntityBase`->`EntidadeBase`, etc.
- [ ] Padronizar `Ativa/Ativo`, nomes de variáveis em inglês (`sub`, `key`, `claims`...)
- [ ] Sufixo DTOs `Request/Response` vs `Requisicao/Resposta`

## Depois
- [ ] Mesma análise no frontend Angular
- [ ] Testes (quando você quiser)
