# Regras de Negócio --- MVP do Sistema Financeiro

## 1. Objetivo do produto

O sistema é uma aplicação pessoal de controle e projeção financeira.

O objetivo principal não é apenas registrar receitas e despesas, mas
permitir que o usuário visualize:

-   quanto possui atualmente;
-   quanto terá nos próximos meses;
-   como receitas e despesas conhecidas afetam o saldo futuro;
-   como uma nova compra ou decisão financeira afetará a projeção dos
    próximos 12 meses.

A pergunta central do produto é:

> "Considerando o que já sei hoje, como minha situação financeira deve
> evoluir nos próximos 12 meses?"

O sistema trabalha com **projeção**, e não com previsão garantida. Ele
só pode considerar informações conhecidas/cadastradas.

> **Veja também:** [`BACKLOG_MVP.md`](./BACKLOG_MVP.md) para épicos decididos (reserva como transferência, aporte recorrente) e fila de desenvolvimento.

------------------------------------------------------------------------

# 2. Saldo atual

O saldo atual representa uma **fotografia manual do dinheiro disponível
na conta hoje**.

### Regras

-   O usuário informa manualmente o saldo atual.
-   O sistema não deve reconstruir o saldo atual a partir de receitas e
    despesas históricas.
-   Eventos anteriores à data atual não devem entrar novamente na
    projeção.
-   A projeção começa a partir desse saldo atual.
-   O saldo atual é independente do saldo da reserva.

### Exemplo

Se hoje o usuário possui R\$ 7.500 na conta:

``` text
Saldo atual = R$ 7.500
```

Um salário que entrou ontem não deve ser adicionado novamente à
projeção, pois seu efeito já está refletido no saldo atual.

------------------------------------------------------------------------

# 3. Receitas

## 3.1 Receita avulsa

Uma receita avulsa possui:

-   descrição;
-   valor;
-   data prevista;
-   situação ativa/inativa, conforme o comportamento já existente no
    sistema.

### Regra

Uma receita avulsa entra na projeção quando sua data for igual ou
posterior à data atual e ela estiver ativa.

Receitas anteriores à data atual não entram na projeção.

------------------------------------------------------------------------

## 3.2 Receita recorrente

Uma receita recorrente possui:

-   descrição;
-   valor;
-   dia do mês;
-   data de início;
-   data de término opcional.

### Regra

O sistema deve gerar logicamente uma ocorrência mensal durante o período
de validade da receita.

Exemplo:

``` text
Salário
R$ 5.000
Dia 5
```

A projeção pode gerar:

``` text
05/10 + R$ 5.000
05/11 + R$ 5.000
05/12 + R$ 5.000
...
```

Não é necessário persistir todas as ocorrências futuras como novos
registros.

------------------------------------------------------------------------

# 4. Despesas

O sistema possui três conceitos de despesa:

-   variável/avulsa;
-   fixa/recorrente;
-   parcelada.

## 4.1 Despesa variável

É uma despesa lançada manualmente para uma data específica.

Possui:

-   descrição;
-   valor;
-   data.

### Regra

A despesa variável representa um evento financeiro conhecido.

Se estiver no futuro, entra na projeção.

Ela não deve automaticamente se transformar em uma despesa recorrente.

Exemplo:

``` text
Mercado
R$ 230
25/09
```

Entra na projeção de setembro.

------------------------------------------------------------------------

## 4.2 Despesa fixa

É uma despesa recorrente mensal.

Possui:

-   descrição;
-   valor;
-   dia do mês;
-   data de início;
-   data de término opcional.

### Regra

O sistema deve gerar logicamente uma ocorrência mensal durante o período
de validade.

Exemplo:

``` text
Aluguel
R$ 1.500
Dia 10
```

A projeção pode gerar:

``` text
10/10 - R$ 1.500
10/11 - R$ 1.500
10/12 - R$ 1.500
...
```

Assim como nas receitas recorrentes, não é necessário persistir todas as
ocorrências futuras.

------------------------------------------------------------------------

## 4.3 Despesa parcelada

Uma compra parcelada representa várias despesas futuras.

Deve possuir, no mínimo:

-   descrição;
-   valor total;
-   quantidade de parcelas;
-   valor da parcela;
-   data da primeira parcela.

### Regra

O sistema deve gerar logicamente as parcelas futuras.

Exemplo:

``` text
TV
R$ 2.000
10 parcelas
R$ 200 por parcela
Primeira parcela: 15/10
```

A projeção considera:

``` text
15/10 - R$ 200
15/11 - R$ 200
15/12 - R$ 200
...
```

Parcelas futuras fazem parte da projeção.

Não é necessário persistir cada ocorrência futura como uma nova entidade
independente se o modelo atual não exigir isso.

------------------------------------------------------------------------

# 5. Reserva financeira

A reserva é um **balde financeiro separado do saldo da conta**.

A reserva possui:

-   saldo atual;
-   meta;
-   progresso.

**IMPORTANTE:** O `SaldoMinimoDesejado` (piso da conta) **não é parte da reserva**. 
É uma configuração da conta que indica o saldo mínimo desejado para se manter na conta corrente.
A reserva é um balde completamente separado.

O usuário pode realizar:

-   aporte pontual (transferência da conta para a reserva);
-   aporte recorrente (transferência automática planejada mensal);
-   retirada (transferência da reserva para a conta).

## Regras

### Aporte

Um aporte é uma **transferência atômica** da conta para a reserva:

1. Diminui `SaldoDisponivel` no valor do aporte
2. Aumenta o saldo da reserva (`Reserva.ValorAtual`) no mesmo valor
3. Persiste `MovimentacaoReserva` (tipo Aporte)

**Validação obrigatória:** Bloquear aporte se `SaldoDisponivel < valor` (saldo insuficiente).

### Retirada

Uma retirada é uma **transferência atômica** da reserva para a conta:

1. Diminui o saldo da reserva (`Reserva.ValorAtual`) no valor da retirada
2. Aumenta `SaldoDisponivel` no mesmo valor
3. Persiste `MovimentacaoReserva` (tipo Retirada)

**Validação obrigatória:** Bloquear retirada se `Reserva.ValorAtual < valor` (reserva insuficiente).

### Importante: não é despesa de consumo

Aportes e retiradas **não criam `Despesa`** no sistema. 
São realocações de dinheiro entre conta e reserva, não gastos de consumo.

A projeção financeira já reflete o `SaldoDisponivel` atualizado após o aporte/retirada,
sem necessidade de criar eventos extras.

### Meta

A meta representa o valor que o usuário deseja acumular na reserva.

Informar meta `0` remove a meta (a reserva fica sem meta e sem progresso).

A reserva não deve ser automaticamente utilizada para corrigir um saldo
negativo da conta.

O sistema pode alertar que a projeção indica uma possível necessidade de
utilizar a reserva, mas a decisão deve permanecer com o usuário.

------------------------------------------------------------------------

# 6. Projeção financeira

A projeção é o núcleo do sistema.

O horizonte padrão do MVP é de **12 meses**.

## Ponto de partida

A projeção começa com:

``` text
Saldo atual
```

Depois disso, o sistema considera os eventos financeiros futuros
conhecidos.

Esses eventos podem vir de:

-   receitas avulsas;
-   receitas recorrentes;
-   despesas variáveis;
-   despesas fixas;
-   parcelas.

## Regra de cálculo

Os eventos devem ser organizados cronologicamente.

O saldo evolui conforme cada evento:

``` text
Saldo inicial
+ Receita
- Despesa
+ Receita
- Despesa
...
= Saldo projetado
```

O saldo resultante de um evento passa a ser o saldo utilizado no próximo
evento.

## Exemplo

Saldo atual:

``` text
R$ 7.500
```

Eventos:

``` text
05/10 + R$ 5.000
10/10 - R$ 1.500
15/10 - R$ 200
20/10 - R$ 100
```

Evolução:

``` text
Saldo inicial: R$ 7.500

05/10 → R$ 12.500
10/10 → R$ 11.000
15/10 → R$ 10.800
20/10 → R$ 10.700
```

O saldo final do mês será:

``` text
R$ 10.700
```

Esse saldo passa a ser a base do mês seguinte.

------------------------------------------------------------------------

# 7. Eventos financeiros

Internamente, o motor de projeção deve trabalhar com um conceito comum
de evento/lancamento financeiro.

Independentemente da origem, um evento deve possuir informações
suficientes para o cálculo, como:

-   data;
-   descrição;
-   valor;
-   tipo: receita ou despesa;
-   origem.

Exemplo:

``` text
05/10 | Salário | +5000 | Receita | Recorrente
10/10 | Aluguel | -1500 | Despesa | Fixa
15/10 | TV 2/10 | -200 | Despesa | Parcelamento
```

O motor não deve precisar conhecer detalhes específicos de cada origem
para calcular o saldo.

------------------------------------------------------------------------

# 8. Projeção mensal

Embora o cálculo interno possa ocorrer evento por evento, a API deve
permitir obter resultados agregados por mês.

Cada mês pode apresentar:

-   saldo inicial;
-   total de receitas previstas;
-   total de despesas previstas;
-   saldo final;
-   menor saldo atingido no período;
-   indicação de saldo negativo, quando aplicável.

Exemplo:

``` text
Outubro
Saldo inicial: R$ 7.500
Receitas: R$ 5.000
Despesas: R$ 1.800
Saldo final: R$ 10.700
```

------------------------------------------------------------------------

# 9. Datas e eventos do mês atual

A projeção deve considerar apenas eventos futuros a partir da data
atual.

Se hoje for dia 22:

``` text
Receita recorrente no dia 05
```

não deve entrar novamente no mês atual.

Ela será considerada a partir do próximo mês.

Isso evita duplicar valores que já deveriam estar refletidos no saldo
atual.

------------------------------------------------------------------------

# 10. Despesas variáveis futuras

No MVP, o sistema **não deve tentar estimar despesas variáveis futuras
automaticamente**.

Se o usuário não cadastrou uma despesa variável futura, ela não deve ser
inventada pelo sistema.

Portanto, a projeção representa:

> "O que acontecerá considerando as receitas e despesas que
> conhecemos/cadastramos."

Orçamentos estimados para gastos variáveis ficam fora do MVP e podem ser
adicionados futuramente.

------------------------------------------------------------------------

# 11. Simulador financeiro

O simulador permite testar uma decisão financeira sem alterar os dados
reais.

Exemplo:

``` text
Compra: TV
Valor: R$ 2.000
Parcelamento: à vista
```

O sistema deve:

1.  calcular a projeção atual;
2.  criar temporariamente o evento correspondente à compra;
3.  recalcular a projeção;
4.  comparar os resultados.

Exemplo:

``` text
Projeção atual
Menor saldo: R$ 8.290

Projeção com compra
Menor saldo: R$ 6.290

Impacto
- R$ 2.000
```

A compra simulada não deve ser persistida.

## Regra importante

O simulador deve reutilizar o mesmo motor de projeção financeira da
projeção normal.

Não criar uma segunda implementação das regras de cálculo.

------------------------------------------------------------------------

# 12. Reserva e projeção

A reserva não deve ser automaticamente incorporada ao saldo projetado da
conta.

Exemplo:

``` text
Saldo da conta: R$ 3.000
Reserva: R$ 10.000
```

Se a projeção chegar a:

``` text
Saldo projetado: -R$ 500
```

o sistema deve indicar que existe uma necessidade potencial de
utilização da reserva.

Porém:

-   não retirar automaticamente R\$ 500 da reserva;
-   não alterar automaticamente o saldo da reserva;
-   não assumir que o usuário utilizará a reserva.

A decisão deve ser manual.

------------------------------------------------------------------------

# 13. Aporte recorrente à reserva

O aporte recorrente permite que o usuário planeje transferências mensais
automáticas da conta para a reserva, refletidas na projeção de 12 meses.

## Características

Um aporte recorrente possui:

-   descrição;
-   valor (maior que zero);
-   dia do mês (1 a 28);
-   data de início;
-   data de término (opcional);
-   status ativo/inativo.

## Regras

### Frequência

No MVP, apenas **frequência mensal** é suportada.

### Impacto na projeção

Cada ocorrência de aporte recorrente gera:

-   **Saída do fluxo da conta** (reduz o saldo projetado disponível);
-   A origem do fluxo é identificada como `AporteRecorrente` (não é despesa de consumo).

### Expansão

Os aportes recorrentes são **expandidos no cálculo da projeção**, não persistidos
como registros individuais mensais.

O dia de referência é ajustado (clamp) ao último dia do mês quando necessário,
seguindo o mesmo padrão de receitas e despesas recorrentes.

### Aportes inativos

Aportes marcados como inativos não geram fluxos futuros na projeção.

Um aporte inativo pode ser **reativado**; ao reativar, volta a gerar fluxos
a partir da data atual (respeitando data de início e fim).

### Relacionamento com aporte pontual

O aporte pontual (imediato) e o aporte recorrente (planejado) são
cadastros distintos:

-   **Aporte pontual**: transferência imediata que altera saldo atual
    da conta e reserva.
-   **Aporte recorrente**: planejamento mensal que aparece na projeção
    futura.

### Exemplo de uso

Contexto: usuário recebe salário no dia 15 e aporta R$ 1.000 na reserva
todo mês.

``` text
Aporte recorrente
Descrição: Aporte mensal reserva
Valor: R$ 1.000
Dia: 15
Ativo: Sim
```

Na projeção de 12 meses, o sistema gera automaticamente:

``` text
15/10 - R$ 1.000 (AporteRecorrente)
15/11 - R$ 1.000 (AporteRecorrente)
15/12 - R$ 1.000 (AporteRecorrente)
...
```

Cada ocorrência **reduz o saldo projetado da conta** na data correspondente.

------------------------------------------------------------------------

# 14. O que NÃO faz parte do MVP

Não implementar neste momento:

-   orçamento estimado para despesas variáveis;
-   investimentos;
-   metas financeiras além da meta da reserva;
-   automação bancária;
-   sincronização com contas bancárias;
-   inteligência artificial para interpretação financeira;
-   status de "previsto" versus "realizado" como regra de negócio
    (existe apenas a marcação de status Ativa/Concluída/Cancelada, ver
    seção 17, sem efeito sobre o saldo atual);
-   alteração automática do saldo atual ao pagar/cancelar lançamentos;
-   uso automático da reserva para cobrir déficit.

Esses itens podem ser avaliados futuramente.

------------------------------------------------------------------------

# 15. Princípios de implementação

O backend deve seguir:

-   Clean Architecture;
-   SOLID;
-   DDD tático leve;
-   separação clara entre domínio, aplicação, infraestrutura e API.

Projetos esperados:

``` text
Financeiro.Api
Financeiro.Application
Financeiro.Domain
Financeiro.Infrastructure
```

Não aplicar DDD excessivamente.

Evitar abstrações sem necessidade.

Não utilizar Generic Repository apenas por convenção.

Repositories devem representar necessidades reais de acesso aos dados.

O motor de projeção deve ser tratado como regra de negócio/aplicação, e
não como responsabilidade do Repository.

------------------------------------------------------------------------

# 16. Regra central resumida

O sistema pode ser resumido da seguinte maneira:

``` text
SALDO ATUAL
    +
EVENTOS FINANCEIROS FUTUROS CONHECIDOS
    ↓
MOTOR DE PROJEÇÃO
    ↓
SALDO AO LONGO DO TEMPO
    ↓
PROJEÇÃO DOS PRÓXIMOS 12 MESES
```

E o simulador:

``` text
PROJEÇÃO ATUAL
    +
EVENTO TEMPORÁRIO
    ↓
MOTOR DE PROJEÇÃO
    ↓
NOVA PROJEÇÃO
    ↓
COMPARAÇÃO
```

O objetivo final é permitir que o usuário entenda não apenas quanto
possui hoje, mas **como suas decisões financeiras afetam seu dinheiro ao
longo dos próximos meses**.

------------------------------------------------------------------------

# 17. Regras complementares implementadas

## 17.1 Status de lançamentos

Receitas, despesas e parcelas possuem status **Ativa**, **Concluída** ou
**Cancelada**. A marcação não altera o saldo atual (ver seção 14).

-   Só um lançamento **ativo** pode ser concluído.
-   Um lançamento **concluído** não pode ser cancelado (é imutável).
-   Apenas lançamentos **ativos** entram na projeção.

## 17.2 Dashboard

O fluxo do mês atual do dashboard é calculado a partir da **mesma projeção**
(seção 11: um único motor), portanto considera apenas eventos a partir da
data atual (seção 9).

-   Receitas e despesas recorrentes só contam se estiverem **vigentes**
    (ativas e dentro de data de início/fim).
-   Aportes recorrentes aparecem separados e **não** entram no resultado do
    mês, pois são transferência para a reserva e não despesa de consumo.

## 17.3 Limites de entrada

Valores aceitos pela API:

-   valor monetário: de R\$ 0,01 até R\$ 1.000.000.000;
-   parcelas: de 1 a 120;
-   dia de referência / vencimento: de 1 a 28;
-   meses de projeção solicitados: de 1 a 60 (padrão 12);
-   senha: de 8 a 72 caracteres;
-   textos: descrição até 200 caracteres, categoria até 100.

## 17.4 Pendências de regra

-   **Parcelamento (seção 4.3):** o documento pede "data da primeira
    parcela" e "valor da parcela"; a implementação atual usa `DataCompra` +
    `DiaVencimentoParcela`, com valor da parcela calculado (resto na última).
    **Proposta (Fase 4):** aceitar `DataPrimeiraParcela` opcional na
    requisição de criação (e na simulação), mantendo o formato atual quando
    omitida. Se informada, as parcelas começam nessa data (respeitando o dia
    de vencimento). Aguardar confirmação antes de alterar o front Angular.

