# MiniTMS – Sistema de Gestão de Transportes

Aplicação full-stack para gestão de transportes, desenvolvida em **C#/.NET 8** com **Blazor Server** como frontend e uma **Web API REST** como backend.

**Desenvolvido para estudar e consolidar conhecimentos no Entity Framework Core** (ORM) e na integração com Blazor Server.

## Funcionalidades

- Gestão de Clientes, Transportadoras e Encomendas
- Dashboard com contagens de encomendas por estado (Pendente, Em Trânsito, Entregue)
- Filtros de encomendas por estado, cliente e data de criação
- Atualização de estado das encomendas (Pendente → Em Trânsito → Entregue)
- API REST documentada com Swagger
- Seed automático de dados na primeira execução

## Stack Tecnológica

| Camada        | Tecnologia                                      |
|---------------|-------------------------------------------------|
| Backend API   | .NET 8 + ASP.NET Core Web API                   |
| ORM           | Entity Framework Core (Code First)              |
| Base de dados | SQLite (compatível com SQL Server)              |
| Frontend      | Blazor Server                                   |
| UI            | Bootstrap 5                                     |
| Comunicação   | HttpClient (IHttpClientFactory) + CORS          |
| Docs          | Swagger / OpenAPI                               |

## Estrutura do Projeto

```
MiniTMS/
├── MiniTMS.Api/              # Backend API
│   ├── Controllers/          # Clients, Carriers, Shipments, Dashboard
│   ├── Data/                 # ApplicationDbContext + DbInitializer
│   ├── Models/               # Entidades (Client, Carrier, Shipment)
│   ├── DTOs/                 # Objetos de transferência de dados
│   └── Program.cs            # Configuração e startup da API
│
├── MiniTMS.Blazor/           # Frontend Blazor Server
│   ├── Components/           # Páginas (Dashboard, Clientes, etc.)
│   ├── Models/               # DTOs para consumo da API
│   └── Program.cs            # Configuração do Blazor + HttpClient
│
└── MiniTMS.sln               # Solução Visual Studio
```

## Como Executar

### Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022 ou VS Code

### 1. Backend (API)

```bash
cd MiniTMS.Api
dotnet run
```

Disponível em: `http://localhost:5090`  
Swagger: `http://localhost:5090/swagger`

### 2. Frontend (Blazor)

Noutro terminal:

```bash
cd MiniTMS.Blazor
dotnet run
```

Disponível em: `http://localhost:5047`

| Página           | Rota               |
|------------------|--------------------|
| Dashboard        | `/dashboard`       |
| Clientes         | `/clientes`        |
| Transportadoras  | `/transportadoras` |
| Encomendas       | `/encomendas`      |

### 3. Dados Iniciais (Seed)

Na primeira execução, a base de dados é criada automaticamente e populada com:

- 3 Clientes
- 3 Transportadoras
- 4 Encomendas com estados variados

Podem ser adicionados mais registos via interface ou directamente pela API.

## Notas Técnicas

- **CORS** – Configurado com política `AllowAll` para desenvolvimento. Em produção deve ser restringido a origens específicas.
- **HttpClient** – O Blazor comunica com a API via `IHttpClientFactory`, usando o cliente nomeado `"ApiClient"`.
- **Base de dados** – SQLite por simplicidade e portabilidade. Trocar para SQL Server requer apenas alterar a connection string e o provider EF Core.

## Autor

**Jaime Mendonça** – [LinkedIn](https://www.linkedin.com/in/jaimemendonca)
