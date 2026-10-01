# Plano de refatoração do backend

Regras: sem testes unitários por enquanto. Uma fase por chat, build ao final (`dotnet build`), commit por fase.
Referência de negócio: `Regras_de_Negocio_MVP_Financeiro.md`.

## Decisões pendentes (Fase 0)
- [x] §14 x código atual: mantido o código atual (concluir/cancelar/atrasados continuam). Revisar o §14 do doc depois
- [ ] Sufixo dos DTOs: `Request/Response` ou `Requisicao/Resposta`?
- [x] Formato de erro: `{ message, codigo, erros }` (compatível com o front; sem ProblemDetails)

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
- [x] Migration `AddVersaoLinhaPerfilFinanceiro` aplicada (Development aplica ao subir)
- [ ] Achado novo: `AporteRecorrente` não tem `IEntityTypeConfiguration` (sem precisão em `Valor`, sem MaxLength, sem tabela explícita) — tratar na Fase 4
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
- [x] Enums tipados nas respostas: `Status` (despesa/receita/parcela) e `Tipo` (movimentação); JSON continua texto\n- [ ] Adiado: `Location` nos 201 (só Aportes tem GET por id); `Origem`/`Tipo`/`Classificacao` da projeção seguem string
## Fase 3 — Bugs de regra (feita, exceto Parcelamento)
- [ ] Parcelamento vs §4.3 (data da primeira parcela / valor da parcela) — DECISÃO PENDENTE: exige mudar o formulário do front (hoje: data da compra + dia de vencimento)
- [x] Dashboard: fluxo do mês vem da projeção (eventos a partir de hoje, §9), recorrências só se vigentes (DataInicio/DataFim), `Aportes` separado; menos consultas
- [x] Limpar meta da reserva: enviar `0` remove a meta (`null` = não alterar)
- [x] Transições de status de despesa/receita (só ativa conclui; concluída não cancela)

## Extras feitos no meio do caminho
- [x] Reativar aporte recorrente (API + botão na tela de Reserva); gráfico do dashboard com valores
- [ ] Reativar também receitas/despesas recorrentes (hoje só desativam)
- [ ] Front: exibir `aportes` no card do fluxo do mês; tratar 429 e `erros` por campo nas telas

## Fase 4 — Arquitetura
- [ ] `IUnitOfWork` (parar de salvar via repositório alheio)
- [x] `ContinueWith` removido (feito na Fase 1)\n- [ ] `AsNoTracking` nas leituras
- [ ] Mover `ProjecaoContextBuilder` para Application
- [ ] Dividir `ProjecaoService` (projeção / dashboard / simulação)
- [ ] `IRelogio` no lugar de `DateTime.UtcNow`
- [ ] Um tipo por arquivo; middleware fora do `Program.cs`

## Fase 5 — Nomes em português (por último)
- [ ] `PasswordHash`->`SenhaHash`, `Map`->`Mapear`, `CurrentUser`->`UsuarioAtual`, `EntityBase`->`EntidadeBase`, etc.
- [ ] Padronizar `Ativa/Ativo`, nomes de variáveis em inglês (`sub`, `key`, `claims`...)

## Depois
- [ ] Mesma análise no frontend Angular
- [ ] Testes (quando você quiser)

