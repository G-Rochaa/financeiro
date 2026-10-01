# Plano de refatoração do backend

Regras: sem testes unitários por enquanto. Uma fase por chat, build ao final (`dotnet build`), commit por fase.
Referência de negócio: `Regras_de_Negocio_MVP_Financeiro.md`.

## Decisões pendentes (Fase 0)
- [ ] Vale o §14 do doc (sem concluir/cancelar/atrasados) ou o código atual?
- [ ] Sufixo dos DTOs: `Request/Response` ou `Requisicao/Resposta`?
- [ ] Formato de erro: ProblemDetails (RFC 7807) + código estável (ex.: `SALDO_INSUFICIENTE`)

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
- [ ] Achado novo: `AporteRecorrente` não tem `IEntityTypeConfiguration` (sem precisão em `Valor`, sem MaxLength, sem tabela explícita) — tratar na Fase 4
- [ ] Revisar manualmente: `appsettings.Development.json` fora do git e chave nunca commitada
- [ ] Futuro: query filter global por `UsuarioId`, refresh token / revogação

## Fase 2 — Erros e retornos
- [ ] `DominioException` no lugar de `ArgumentException`/`InvalidOperationException` no domínio
- [ ] Remover `(Parameter 'x')` das mensagens
- [ ] Middleware com ProblemDetails e códigos; LogWarning para 4xx
- [ ] Renomear `ApplicationException` própria (conflita com System)
- [ ] `ActionResult<T>`, 201 + Location, 204, `ProducesResponseType`
- [ ] `Enum.IsDefined` / enums tipados nos DTOs (`Tipo`, `Status`, `Origem`...)
- [ ] Mensagens sem `:C` dependente de cultura

## Fase 3 — Bugs de regra
- [ ] Parcelamento vs §4.3 (data da primeira parcela / valor da parcela)
- [ ] Dashboard: critérios de data coerentes e respeitar DataInicio/DataFim
- [ ] Permitir limpar meta da reserva (`null`)
- [ ] Validar transições de status (concluir despesa cancelada)

## Fase 4 — Arquitetura
- [ ] `IUnitOfWork` (parar de salvar via repositório alheio)
- [ ] Remover `ContinueWith`, usar `AsNoTracking` nas leituras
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
