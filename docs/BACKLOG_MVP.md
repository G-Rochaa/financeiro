# Horizonte — backlog MVP (fonte para bot de engenharia)

**Repo:** `G-Rochaa/financeiro`  
**Branch de trabalho:** `develop`  
**Branch estável publicada:** `main`  
**Status do produto:** MVP em uso pessoal (ainda não versionar obsessivamente)  
**Última atualização:** 2026-09-29  
**PO:** Gustavo + Deds  

Leia também: `docs/Regras_de_Negocio_MVP_Financeiro.md` (develop) e este arquivo antes de implementar.

---

## Como usar este backlog

- Itens **Decidido** = regra de negócio fechada; implementar conforme especificado.
- Itens **Aberto** = ainda em entrevista PO; não implementar sem nova decisão.
- Cada épico tem: objetivo, regra, critérios de aceite, notas técnicas, fora de escopo.
- Preferir PRs pequenos na `develop`. Promoção `develop` → `main` = release estável (processo separado).

---

## Épico 1 — Reserva como transferência (A) ✅ Decidido

### Objetivo
Eliminar a necessidade de "despesa fantasma" ao aportar na reserva. Conta e reserva passam a ser vasos comunicantes.

### Regra de negócio
- **Aporte** = transferência atômica **conta → reserva**:
  1. Diminui `SaldoDisponivel` no valor do aporte
  2. Aumenta `Reserva.ValorAtual` no mesmo valor
  3. Persiste `MovimentacaoReserva` (tipo Aporte)
- **Retirada** = inverso **reserva → conta** (mesma atomicidade)
- **Não** criar `Despesa` / não tratar como gasto de consumo
- Valores de movimentação: `> 0`
- Retirada: bloquear se `Reserva.ValorAtual` insuficiente (já existe espírito dessa regra)
- Aporte: **bloquear obrigatoriamente** se `SaldoDisponivel < valor` (não deixar saldo negativo por aporte). Se o produto depois permitir saldo negativo na conta por outros motivos, aporte ainda não deve criar negativo "escondido".

### Critérios de aceite
- [x] Após aporte de X, `SaldoDisponivel` cai X e `Reserva.ValorAtual` sobe X (mesma transação/unidade de trabalho)
- [x] Após retirada de X, inverso
- [x] Falha de validação não altera nenhum dos dois saldos
- [x] Projeção imediatamente seguinte usa o `SaldoDisponivel` já atualizado (sem evento extra de "despesa")
- [x] UI/API de reserva deixa claro que é transferência, não gasto
- [x] Doc `Regras_de_Negocio_MVP_Financeiro.md` atualizado (linguagem: piso da conta ≠ reserva)

### Notas técnicas (orientação, não prescritivas)
- Ponto natural: serviço de perfil / movimentação de reserva (`PerfilFinanceiroService` ou equivalente)
- Garantir atomicidade (mesmo aggregate/transaction)
- Testes de domínio/aplicação cobrindo sucesso + saldo insuficiente

### Fora de escopo deste épico
- Aporte recorrente futuro (Épico 2)
- Investimentos como entidade separada
- WhatsApp / chatbot

---

## Épico 2 — Aporte recorrente na projeção (B) ✅ Implementado

### Objetivo
A projeção de 12 meses reflete aportes **conhecidos e repetidos** (ex.: R$1000 todo dia 15), sem exigir lançamento manual todo mês só para o motor "achar" a saída.

### Contexto de uso (persona Gustavo)
- Rendas ~dia 30 e ~dia 15
- Dia 30: recebe e paga contas
- Dia 15: recebe e aporta ~R$1000; resto no mês
- Sobra fim de mês pode ir à reserva (pode continuar manual)
- Automação externa = pós-MVP; recorrência cadastrada no app é suficiente

### Regra de negócio
- Existe **AporteRecorrente** (nome a definir no domínio): valor `> 0`, dia do mês `1–28`, opcional início/fim, flag `Ativa`
- Frequência MVP: **somente Mensal** (igual receitas/despesas recorrentes)
- Na projeção: cada ocorrência gerada é
  - saída do fluxo da **conta** (reduz saldo projetado da conta)
  - entrada na **reserva projetada** (se o modelo de projeção já expõe evolução da reserva; se hoje a reserva é só snapshot, no mínimo a conta deve refletir a saída — evoluir reserva projetada é desejável no mesmo épico se barato)
- **Não** é despesa de consumo; origem distinta no motor (ex.: `Origem = AporteReserva` / similar)
- Ocorrências: seguir padrão atual de recorrências (**expandir no cálculo**, não persistir cada mês), salvo decisão técnica documentada no PR
- Dia clampado ao último dia do mês quando necessário (mesmo padrão das outras recorrências)
- Aporte pontual (Épico 1) continua existindo; recorrente é cadastro separado "planejado"

### Critérios de aceite
- [x] CRUD (API + UI mínima) de aporte recorrente ativo
- [x] `GET` projeção 12m mostra saídas nos dias corretos enquanto ativo
- [x] Desativar recorrência remove eventos futuros da projeção
- [x] Simulador de compra continua coerente (mesmo motor)
- [x] Doc de regras atualizado com o conceito e exemplos (dia 15 / R$1000)

### Notas técnicas
- `ExpansorFluxosCaixa` + `MotorProjecaoFinanceira`
- Alinhar "hoje" com `DataReferenciaProjecao` (America/Sao_Paulo)
- Se evolução da reserva na projeção não existir, abrir subtarefa: ou (i) só debitar conta na projeção e documentar, ou (ii) projetar `Reserva.ValorAtual` mês a mês — **preferir (ii)** se o custo for baixo
- Testes serão adicionados pelo PO posteriormente (não incluídos neste épico)

### Fora de escopo
- Chatbot / WhatsApp preenchendo aportes
- Frequências além de mensal
- "Investimento" como produto separado da reserva (Épico futuro / aberto)

---

## Épico 3 — Linguagem piso vs reserva 🟡 Depende de A (doc + UX)

### Objetivo
Acabar com confusão: `SaldoMinimoDesejado` = **piso da conta**; reserva = balde separado.

### Critérios de aceite
- [ ] Doc e labels de UI usam "piso da conta" / equivalente
- [ ] Remover/corrigir trechos que chamam piso de "reserva mínima"

---

## Backlog aberto (entrevista PO — não implementar ainda)

| ID | Tema | Por quê | Dependência |
|----|------|---------|-------------|
| O1 | Investimentos vs reserva (entidades distintas?) | Usuário mistura "aporte investimento" com reserva do app | Depois A+B estáveis |
| O2 | Concluir/pagar lançamento atualiza saldo? | Hoje só muda status; saldo manual | Independente; UX crítica |
| O3 | Itens atrasados (ativo com data &lt; hoje) | Papel de alerta vs forçar conclusão | O2 |
| O4 | Categorias (texto livre → catálogo?) | MVP ok com string; SaaS pode precisar | Pós ou fim do MVP |
| O5 | Patrimônio líquido (saldo+reserva) no DTO | Cosmético no PR #2 | Cosmético |
| O6 | Versionamento / PR develop→main | Processo de release do MVP | Quando A+B + estabilidade |
| O7 | Pós-MVP (SaaS, open banking, IA, WhatsApp) | Fila explícita; não bloqueia MVP | Depois do MVP fechado |

---

## Definição de pronto do MVP (produto)

MVP "fechado" para o Gustavo:
1. Saldo + lançamentos confiáveis  
2. Projeção 12m confiável para decidir  
3. Simulador óbvio  
4. Reserva/piso claros — **inclui Épico 1 e 2**

---

## Ordem sugerida de implementação

1. Épico 1 (A) + testes  
2. Épico 3 (doc/UX linguagem) em paralelo ou no mesmo PR de A  
3. Épico 2 (B) + testes + doc  
4. Retomar entrevista PO nos itens O1–O7  

---

## Changelog

| Data | Mudança |
|------|---------|
| 2026-09-29 | Criado. A e B **decididos**. Backlog estruturado para bot sênior. |
