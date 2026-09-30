## Descrição

Implementa o **Épico B** do backlog MVP: aporte recorrente mensal refletido na projeção de 12 meses da conta.

A funcionalidade permite que o usuário planeje transferências mensais automáticas da conta para a reserva, que aparecem como saídas na projeção financeira, sem precisar lançar manualmente cada mês.

## Mudanças principais

### Backend (ASP.NET + DDD)

- **Entidade `AporteRecorrente`**: Segue o mesmo padrão de `ReceitaRecorrente` e `DespesaRecorrente`
  - Propriedades: `Descricao`, `Valor` (> 0), `DiaReferencia` (1-28), `DataInicio`, `DataFim` (opcional), `Ativa`
  - Validações no domínio garantem valor positivo e dia dentro do intervalo válido
  - Método `Desativar()` para remover da projeção futura

- **Repositório e Serviço**:
  - `IAporteRecorrenteRepository` + implementação em `AporteRecorrenteRepository`
  - `IAporteRecorrenteService` + implementação em `AporteRecorrenteService`
  - CRUD completo + endpoint de desativação

- **API Controller**: `AportesRecorrentesController`
  - `GET /api/aportes-recorrentes` - Listar todos
  - `GET /api/aportes-recorrentes/{id}` - Obter por ID
  - `POST /api/aportes-recorrentes` - Criar novo
  - `PUT /api/aportes-recorrentes/{id}` - Atualizar
  - `DELETE /api/aportes-recorrentes/{id}` - Desativar

- **Expansão na projeção**: `ExpansorFluxosCaixa`
  - Adiciona parâmetro `IEnumerable<AporteRecorrente> aportesRecorrentes`
  - Aportes ativos geram fluxos mensais com origem `"AporteRecorrente"` e tipo `Despesa` (saída da conta)
  - Dia é clampado ao último dia do mês quando necessário (ex: dia 28 em fevereiro)
  - Respeita `DataInicio`, `DataFim` e flag `Ativa`

- **Migration**: `20260930000000_AddAporteRecorrente`
  - Cria tabela `AportesRecorrentes` com índice em `UsuarioId`

### Frontend (Angular)

- **Models**: Adiciona `AporteRecorrente`, `CriarAporteRecorrenteRequest`, `AtualizarAporteRecorrenteRequest`

- **Service**: `ReservaService`
  - Métodos para listar, criar, atualizar e desativar aportes recorrentes
  - Integração com API `/api/aportes-recorrentes`

- **UI na página de Reserva**:
  - Nova seção "Aportes recorrentes mensais" com formulário de criação
  - Lista de aportes planejados com botão de desativação
  - Validação de campos (descrição obrigatória, valor > 0, dia 1-28)
  - Feedback com toasts de sucesso/erro

### Documentação

- **`docs/Regras_de_Negocio_MVP_Financeiro.md`**: Nova seção §13 explicando aportes recorrentes
  - Características, regras, exemplo de uso
  - Diferença entre aporte pontual (imediato) e recorrente (planejado)

- **`docs/BACKLOG_MVP.md`**: Marca Épico B como ✅ Implementado com critérios de aceite checados

- **`docs/CONTRIBUICAO.md`**: Novo guia de contribuição
  - Convenções de branches (`feature/*`, `hotfix/*`, **nunca** `cursor/*`)
  - Fluxo de trabalho git
  - Estrutura de PR com seção "Para aprender / raciocínio"
  - Princípios técnicos

## Para aprender / raciocínio

### Decisões de domínio

1. **Por que tipo `Despesa` no fluxo?**
   - O aporte é uma **saída da conta** (reduz `SaldoDisponivel` projetado)
   - Mas **não é despesa de consumo** — é transferência para reserva
   - A origem `"AporteRecorrente"` diferencia claramente de `"DespesaRecorrente"`
   - O motor de projeção trata ambos como saídas, mas o contexto semântico é preservado

2. **Por que seguir o padrão de recorrentes existentes?**
   - Coerência arquitetural: `ReceitaRecorrente` e `DespesaRecorrente` já funcionam assim
   - Reutiliza `ExpandirRecorrente()` sem duplicar lógica
   - Validações de dia (1-28), clamp automático, respeito a início/fim
   - Reduz curva de aprendizado para desenvolvedores futuros

3. **Por que não persistir cada mês?**
   - MVP: projeção é **cálculo sob demanda**, não histórico
   - Economiza espaço e simplifica modelo de dados
   - Se no futuro precisar "materializar" aportes, é evolução natural (sem quebrar o existente)

4. **Por que desativar em vez de deletar?**
   - Soft delete preserva auditoria: usuário pode ver o que foi planejado
   - Consistente com outras recorrências (todas têm flag `Ativa`)
   - Simplicidade na query: `WHERE Ativa = true`

### Espelhamento das recorrências existentes

| Aspecto | ReceitaRecorrente | DespesaRecorrente | AporteRecorrente |
|---------|-------------------|-------------------|------------------|
| Valor | > 0 | > 0 | > 0 ✅ |
| Dia | 1-28 | 1-28 | 1-28 ✅ |
| Início/Fim | Sim/Opcional | Sim/Opcional | Sim/Opcional ✅ |
| Flag Ativa | Sim | Sim | Sim ✅ |
| Expansão | ExpansorFluxosCaixa | ExpansorFluxosCaixa | ExpansorFluxosCaixa ✅ |
| Tipo fluxo | Receita | Despesa | Despesa (saída) ✅ |
| Origem | "ReceitaRecorrente" | "DespesaRecorrente" | "AporteRecorrente" ✅ |

### Fora de escopo (conforme backlog)

- ❌ Projeção mês a mês da evolução da reserva (MVP foca na conta)
- ❌ Frequências além de mensal (semanal, quinzenal)
- ❌ Automação via chatbot/WhatsApp
- ❌ Investimentos como entidade separada

### Próximos passos (sugeridos, não deste PR)

- UI de edição inline de aporte recorrente
- Visualização gráfica da evolução da reserva na projeção
- Notificação quando aporte recorrente se aproxima (dia 14 avisa que no dia 15 sairá o valor)

## Critérios de aceite (Épico B) ✅

- [x] CRUD (API + UI mínima) de aporte recorrente ativo
- [x] `GET` projeção 12m mostra saídas nos dias corretos enquanto ativo
- [x] Desativar recorrência remove eventos futuros da projeção
- [x] Simulador de compra continua coerente (mesmo motor)
- [x] Doc de regras atualizado com o conceito e exemplos (dia 15 / R$1000)

## Validação e testes

### Validação de domínio (implementada)
- Valor <= 0: `ArgumentException`
- Dia < 1 ou > 28: `ArgumentException`
- Data fim < data início: `ArgumentException`

### Testes automatizados
- **Não incluídos neste PR** conforme decisão do PO
- Cobertura de testes será adicionada posteriormente

### Validação manual sugerida
- Criar aporte recorrente → aparece na lista
- Desativar → some da projeção
- Aporte com data fim → para de aparecer após o fim
- Projeção 12m mostra aportes recorrentes nos dias corretos

## Checklist

- [x] Código compilável (backend em C#)
- [x] Migration criada
- [x] Endpoints testáveis via Swagger/Postman
- [x] UI Angular funcional
- [x] Documentação atualizada em português
- [x] Guia de contribuição criado
- [x] Commits com mensagens claras em português
- [x] Branch `feature/*` (não `cursor/*`)
- [ ] Testes automatizados (serão adicionados posteriormente pelo PO)

## Referências

- **Épico B**: `docs/BACKLOG_MVP.md` linhas 60-100
- **Regras de negócio**: `docs/Regras_de_Negocio_MVP_Financeiro.md` §13
- **PR anterior (Épico A)**: #4
