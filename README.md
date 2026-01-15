# 💰 Controle Financeiro

Aplicação web para controle de gastos pessoais, permitindo o cadastro de categorias e transações financeiras, com visualização organizada das entradas e saídas.

Este projeto foi desenvolvido com foco em boas práticas, separação de responsabilidades e integração entre frontend e backend via API REST.

---

## 📌 Funcionalidades

- Cadastro de categorias
- Cadastro de transações (entrada e saída)
- Listagem de transações
- Remoção de categorias e transações
- Controle básico de gastos
- Integração entre frontend e backend

---

## 🛠️ Tecnologias Utilizadas

### 🔙 Backend
- C#
- .NET
- ASP.NET Web API
- Entity Framework Core
- SQLite / SQL Server
- Migrations versionadas

### 🔜 Frontend
- React
- TypeScript
- Material UI (MUI)
- Axios

---

## ▶️ Como rodar o projeto

### ✅ Pré-requisitos
- .NET SDK 7 ou superior
- Node.js
- Git

---

### 🔙 Backend

```bash
cd ControleDeGastos
dotnet restore
dotnet ef database update
dotnet run
```

A API será iniciada em:
```
https://localhost:7044
```

---

### 🔜 Frontend

```bash
cd frontend
npm install
npm run dev
```

A aplicação estará disponível em:
```
http://localhost:5173
```
---

- Projeto estruturado seguindo princípios básicos de organização e responsabilidade única.

