# Horizonte — backlog MVP (fonte para bot de engenharia)

**Repo:** `G-Rochaa/financeiro`  
**Branch de trabalho:** `develop`  
**Branch estável publicada:** `main`  
**Status do produto:** MVP em uso pessoal (ainda não versionar obsessivamente)  
**Última atualização:** 2026-09-30  
**PO:** Gustavo + Deds  

Leia também: `docs/Regras_de_Negocio_MVP_Financeiro.md` (develop) e este arquivo antes de implementar.

---

## Como usar este backlog

- Itens **Decidido** = regra de negócio fechada; implementar conforme especificado.
- Itens **Aberto** = ainda em entrevista PO; não implementar sem nova decisão.
- Cada épico tem: objetivo, regra, critérios de aceite, notas técnicas, fora de escopo.
- Preferir PRs pequenos na `develop`. Promoção `develop` → `main` = release estável (processo separado).
- **IMPORTANTE:** Discussão de funcionalidade ≠ aprovação de implementação. PO (Gustavo) faz pareamento com Forge para implementar código.

---

## ✅ FEITO — Implementado e merged na `develop`

**Implementado:** Reserva como transferência atômica conta ↔ reserva + validação hard-block de saldo insuficiente.  
**Detalhes:** Ver histórico do PR #4.

### Épico B — Aporte recorrente mensal na projeção (PR #5)

**Implementado:** Aporte recorrente mensal refletido na projeção de 12 meses (saída da conta + evolução da reserva projetada).  
**Detalhes:** Ver histórico do PR #5.

### Docs backlog inicial (PR #3)

**Implementado:** Documentação estruturada inicial do backlog MVP.

---

## 🚀 PACOTE 0.1.0 — Hoje (aprovado para documentação)

**Status:** Aprovado para documentação. Implementação será realizada pelo PO (Gustavo) em pareamento com Forge posteriormente.  
**Ordem de implementação:** 1 → 3 → 2 → 4

### 1. JWT secret via User Secrets / env (feature/jwt-secret-env)

**Objetivo:** JWT gerado apenas com secret real de User Secrets ou variável de ambiente; falhar na inicialização se placeholder `CHANGE_ME` ainda estiver presente; remover chave frágil do appsettings commitado.

**Critério de aceite:**
- [ ] API inicia apenas com secret real (User Secrets ou env)
- [ ] Falha explícita (fail-fast) se `CHANGE_ME` ou placeholder detectado
- [ ] Login emite token válido após configuração

---

### 2. Fechar cadastro público via flag (feature/fechar-signup)

**Objetivo:** Flag de configuração `Auth:PermitirRegistro=false` como padrão em ambiente Production desabilita endpoint `/api/auth/registrar`.

**Critério de aceite:**
- [ ] Registro retorna 403/404 quando flag desabilitada
- [ ] Login continua funcionando normalmente
- [ ] Default em Production = `false`

---

### 3. HTTPS redirect (feature/https-dogfood)

**Objetivo:** `UseHttpsRedirection` ativo (+ HSTS quando não Development se hospedagem permitir).

**Critério de aceite:**
- [ ] Requisições HTTP redirecionam para HTTPS em ambiente dogfood
- [ ] Configuração condicional conforme ambiente

---

### 4. Versão visível na UI (feature/versao-ui)

**Objetivo:** Bump de versão (`package.json` era 0.0.0 → 0.1.0 ou 0.1.0-dev) e exibição na interface (footer ou tela "sobre").

**Critério de aceite:**
- [ ] Versão 0.1.0 (ou 0.1.0-dev) visível na UI após login
- [ ] `package.json` atualizado

---

**Nota sobre promoção `develop` → `main`:** Checklist de pós-uso estável; não é PR de código hoje. Rate limit fora do pacote mínimo de hoje.

---

## 📋 PRÓXIMO SLICE — Após 0.1.0

### "Baixa" / confirmação de movimento no saldo

**Contexto atual:** `SaldoDisponivel` é atualizado manualmente (PUT perfil). Hoje, apenas operações de reserva (aporte/retirada) movimentam saldos automaticamente. Marcar despesa como "Concluir" **não** debita o saldo automaticamente.

**Direção:** Saldo derivado de movimentos + confirmação (baixa), ao invés de 100% automático sem controle. Especificação detalhada será definida após estabilização do pacote 0.1.0.

---

## 🔮 DEPOIS — Funcionalidades futuras

### Hero à vista × parcelamento

**Objetivo:** Overlay de simulação "à vista × N parcelas" via caminho C→B (validação barata no simulador atual primeiro; overlay mínimo somente após 0.1.0).

### Épico 3 — Linguagem piso vs reserva (doc + UX)

**Objetivo:** Eliminar confusão terminológica: `SaldoMinimoDesejado` = piso da conta; reserva = balde separado.  
**Status:** Aberto se ainda houver necessidade após melhorias anteriores.

### Backlog aberto (O1–O4)

Itens em entrevista PO (não implementar ainda):

| ID | Tema | Status |
|----|------|--------|
| O1 | Investimentos vs reserva (entidades distintas?) | Pós-MVP; usuário mistura conceitos |
| O2 | Concluir/pagar lançamento atualiza saldo? | Será tratado no slice "Baixa" |
| O3 | Itens atrasados (ativo com data < hoje) | Dependente de O2 |
| O4 | Categorias (texto livre → catálogo?) | Pós-MVP ou fim do MVP |

---

## 🚫 FORA DE ESCOPO — Não implementar agora

- Hero no motor agora (overlay barato via simulador primeiro)
- Rate limit (fora do pacote mínimo 0.1.0)
- Open banking
- WhatsApp / chatbot
- SaaS multi-tenant
- Saldo 100% automático sem confirmação (baixa)

---

## Definição de pronto do MVP (produto)

MVP "fechado" para o Gustavo:
1. Saldo + lançamentos confiáveis  
2. Projeção 12m confiável para decidir  
3. Simulador óbvio  
4. Reserva/piso claros — **inclui Épico A e B** ✅

---

## Épico 2 — Aporte recorrente na projeção (B) ✅ Implementado
## Changelog

| Data | Mudança |
|------|---------|
| 2026-09-30 | Épicos A e B marcados como **implementados** (develop). Pacote 0.1.0 especificado (JWT, signup, HTTPS, versão UI). Próximo slice (baixa) e fora de escopo atualizados. |
| 2026-09-29 | Criado. A e B **decididos**. Backlog estruturado para bot sênior. |
