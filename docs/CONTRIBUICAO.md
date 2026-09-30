# Guia de Contribuição

## Convenções de branches

Este projeto utiliza as seguintes convenções para branches:

- `main` - Branch estável de produção
- `develop` - Branch de desenvolvimento (base para features)
- `feature/*` - Branches de novas funcionalidades (ex: `feature/aporte-recorrente-reserva`)
- `hotfix/*` - Branches de correções urgentes

**IMPORTANTE:** Não utilize o padrão `cursor/*` para branches. Use sempre `feature/*` ou `hotfix/*`.

## Fluxo de trabalho

1. Crie uma branch a partir de `develop`:
   ```bash
   git checkout develop
   git pull origin develop
   git checkout -b feature/nome-da-funcionalidade
   ```

2. Faça commits com mensagens claras em português:
   ```bash
   git commit -m "Adiciona entidade AporteRecorrente"
   ```

3. Faça push da branch:
   ```bash
   git push -u origin feature/nome-da-funcionalidade
   ```

4. Abra um Pull Request apontando para `develop`

## Pull Requests

### Estrutura do PR

- **Título**: Claro e descritivo em português
- **Corpo**: Deve incluir:
  - Descrição das mudanças
  - Seção "Para aprender / raciocínio" explicando o pensamento por trás das decisões
  - Referências a issues ou documentação relacionada

### Exemplo de corpo de PR

```markdown
## Descrição

Implementa o Épico B - Aporte Recorrente na projeção financeira.

## Mudanças principais

- Adiciona entidade `AporteRecorrente` com validações
- Atualiza `ExpansorFluxosCaixa` para incluir aportes recorrentes
- Cria endpoints CRUD para gerenciar aportes recorrentes
- Adiciona testes de expansão e validação

## Para aprender / raciocínio

O aporte recorrente segue o mesmo padrão de `ReceitaRecorrente` e `DespesaRecorrente`:
- Valor > 0, dia 1-28, início/fim opcional, flag Ativa
- Expandido no cálculo (não persiste cada mês)
- Na projeção, aparece como origem "AporteRecorrente" com tipo Despesa 
  (é saída da conta, mas não é despesa de consumo)

A decisão de não criar uma segunda projeção da reserva mês a mês foi 
mantida: o MVP foca na projeção da conta. A reserva é auxiliar.

## Testes

- [x] Testes unitários de expansão
- [x] Testes de validação de domínio
- [x] Testes de clamp de dia
- [x] Testes de item inativo ignorado
```

## Documentação

Toda documentação deve ser escrita em **português**.

Arquivos de documentação principais:
- `docs/BACKLOG_MVP.md` - Backlog e épicos do produto
- `docs/Regras_de_Negocio_MVP_Financeiro.md` - Regras de negócio detalhadas
- `docs/DECISOES_MVP_RESERVA.md` - Decisões sobre a funcionalidade de reserva
- `docs/CONTRIBUICAO.md` - Este arquivo

## Princípios técnicos

- **Backend**: Clean Architecture, SOLID, DDD tático leve
- **Frontend**: Angular moderno, componentes standalone
- Evite overengineering no MVP
- Priorize código legível e testável
- Siga os padrões existentes no projeto

## Testes

Execute os testes antes de abrir um PR:

```bash
# Backend
cd backend
dotnet test

# Frontend
cd frontend
npm test
```

## Contato

Para dúvidas sobre o processo de contribuição, entre em contato com os mantenedores do projeto.
