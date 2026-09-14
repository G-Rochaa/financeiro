# Horizonte — Controle e Projeção Financeira

## Estrutura

```
backend/                      ASP.NET Core (Clean Architecture)
  Financeiro.Domain/
  Financeiro.Application/
  Financeiro.Infrastructure/
  Financeiro.Api/
frontend/                     Angular 17 (standalone + lazy routes)
```

Mockups locais ficam em `ImagesProjeto/` (ignorado pelo git).

## Backend

- .NET 10, EF Core, SQL Server, JWT

```bash
dotnet ef database update --project backend/Financeiro.Infrastructure --startup-project backend/Financeiro.Api
dotnet run --project backend/Financeiro.Api --launch-profile http
```

API local: `http://localhost:5104`

## Frontend

```bash
cd frontend
npm start
```

App local: `http://localhost:4200` (API em `environment.ts` → `http://localhost:5104/api`)

## Endpoints principais

| Método | Rota | Descrição |
|--------|------|-----------|
| POST | `/api/auth/registrar` | Criar conta |
| POST | `/api/auth/login` | Login (JWT) |
| GET | `/api/dashboard` | Visão geral |
| GET | `/api/projecao` | Projeção 12 meses |
| POST | `/api/simulacoes/compra` | Simular compra |
