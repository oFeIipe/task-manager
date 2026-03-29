# ✅ Task Manager API

API RESTful desenvolvida em **ASP.NET Core** para gerenciamento de tarefas, permitindo criar, listar, buscar, atualizar e excluir tarefas.

Projeto desenvolvido durante o curso de **C# da [Rocketseat](https://www.rocketseat.com.br/)**.

---

## 🚀 Tecnologias utilizadas

- .NET 8
- ASP.NET Core Web API
- Swagger / OpenAPI

---

## ▶️ Como rodar o projeto

### Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download)

### Passos

1. Clone o repositório:
```bash
git clone https://github.com/seu-usuario/task-manager-api.git
```

2. Acesse a pasta do projeto:
```bash
cd task-manager-api
```

3. Rode a aplicação:
```bash
dotnet run
```

4. Acesse o Swagger no navegador:
```
https://localhost:7080/swagger
```

---

## 📋 Endpoints

| Método | Endpoint           | Descrição                          |
|--------|--------------------|------------------------------------|
| POST   | /api/tasks         | Criar uma nova tarefa              |
| GET    | /api/tasks         | Listar todas as tarefas            |
| GET    | /api/tasks/{id}    | Buscar uma tarefa pelo ID          |
| PUT    | /api/tasks/{id}    | Atualizar informações de uma tarefa|
| DELETE | /api/tasks/{id}    | Excluir uma tarefa pelo ID         |

---

## 📦 Exemplo de requisição

### POST /api/tasks

```json
{
  "name": "Estudar C#",
  "description": "Assistir as aulas do módulo 3",
  "priority": "High",
  "status": "Pending",
  "dueDate": "2026-12-31T23:59:59"
}
```

### Resposta — 201 Created

```json
{
  "id": "b2c3d4e5-f6a7-8901-bcde-f12345678901",
  "name": "Estudar C#"
}
```

---

## ✅ Regras de negócio e validações

- `name` é obrigatório e deve ter no máximo **100 caracteres**
- `description` é opcional e deve ter no máximo **500 caracteres**
- `dueDate` deve ser uma **data futura** — não pode ser no passado
- `priority` aceita apenas os valores: `Low`, `Medium`, `High`
- `status` aceita apenas os valores: `Pending`, `InProgress`, `Completed`
- IDs são gerados automaticamente pelo sistema (GUID)

---

## 📊 Status Codes

| Status | Quando usar              | Descrição                                      |
|--------|--------------------------|------------------------------------------------|
| 200    | Consultas                | Requisição bem-sucedida, dados retornados.     |
| 201    | Criação de tarefa        | Tarefa criada com sucesso.                     |
| 204    | Exclusão / lista vazia   | Operação concluída sem conteúdo para retornar. |
| 400    | Dados inválidos          | Requisição malformada ou campos inválidos.     |
| 404    | Recurso não encontrado   | ID não corresponde a nenhuma tarefa.           |
| 500    | Erro interno             | Exceções não tratadas ou falhas internas.      |

---

## 📁 Estrutura do projeto

```
TaskManager/
├── API/
│   └── Controllers/
│       └── TaskController.cs
├── Application/
│   └── UseCases/
│       └── Task/
│           ├── Create/
│           │   └── CreateTaskUseCase.cs
│           ├── Delete/
│           │   └── DeleteTaskUseCase.cs
│           ├── GetAll/
│           │   └── GetAllTasksUseCase.cs
│           ├── GetById/
│           │   └── GetTaskByIdUseCase.cs
│           └── Update/
│               └── UpdateTaskUseCase.cs
├── Communication/
│   ├── Enums/
│   │   ├── Priority.cs
│   │   └── Status.cs
│   ├── Exceptions/
│   │   └── NotFoundException.cs
│   ├── Model/
│   │   └── TaskModel.cs
│   ├── Request/
│   │   ├── RequestCreateTaskJson.cs
│   │   └── RequestUpdateTaskJson.cs
│   └── Response/
│       ├── ResponseCreatedTaskJson.cs
│       └── ResponseErrorsJson.cs
└── Program.cs
```

---
