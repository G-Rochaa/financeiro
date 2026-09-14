# Horizonte — Backend Financeiro

API de controle e projeção financeira pessoal.

## Stack

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core + SQL Server
- JWT Authentication
- Clean Architecture

## Estrutura

```
src/
  Financeiro.Domain/          Entidades, motor de projeção
  Financeiro.Application/     Use cases e DTOs
  Financeiro.Infrastructure/  EF Core, repositórios, JWT
  Financeiro.Api/             Controllers e endpoints
```

## Pré-requisitos

- .NET SDK 10+
- SQL Server (LocalDB ou instância local)

## Configuração

1. Ajuste a connection string em `src/Financeiro.Api/appsettings.json`
2. Aplique as migrations:

```bash
dotnet ef database update --project src/Financeiro.Infrastructure --startup-project src/Financeiro.Api
```

3. Execute a API:

```bash
dotnet run --project src/Financeiro.Api
```

A API sobe em `https://localhost:7xxx` (ver `launchSettings.json`).

## Endpoints principais

| Método | Rota | Descrição |
|--------|------|-----------|
| POST | `/api/auth/registrar` | Criar conta |
| POST | `/api/auth/login` | Login (retorna JWT) |
| GET | `/api/dashboard` | Visão geral (alinhada ao mockup Horizonte) |
| GET | `/api/projecao` | Projeção 12 meses |
| POST | `/api/simulacoes/compra` | Simular compra |
| CRUD | `/api/receitas`, `/api/despesas`, etc. | Cadastros |

Todos os endpoints (exceto auth) exigem header `Authorization: Bearer {token}`.

## Exemplo rápido

```bash
# Registrar
curl -X POST https://localhost:PORT/api/auth/registrar \
  -H "Content-Type: application/json" \
  -d '{"nome":"João","email":"joao@email.com","senha":"Senha@123"}'

# Simular compra
curl -X POST https://localhost:PORT/api/simulacoes/compra \
  -H "Authorization: Bearer TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"descricao":"TV","valorTotal":2000,"numeroParcelas":1,"dataCompra":"2026-09-07","diaVencimentoParcela":10}'
```
