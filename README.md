# Ecommerce API

API REST de pedidos (Orders) construída em **.NET 10**, seguindo **Clean Architecture** e **CQRS com MediatR**. Inclui autenticação JWT, persistência em SQLite via EF Core, validação com FluentValidation e testes unitários com xUnit.

O domínio gira em torno de duas entidades: `OrderEntity` (Id, CustomerId, Status, CreatedAt, Items) e `OrderItemEntity` (Id, OrderId, ProductName, Quantity, UnitPrice). O `Status` é um enum (`Pending`, `Confirmed`, `Cancelled`). A API expõe a criação, a listagem paginada, a consulta por ID e o cancelamento do pedido.

### Regras de negócio (garantidas no domínio)

Todas as invariantes ficam dentro das entidades (`Domain`), não na camada de aplicação:

- **Um pedido deve ter pelo menos 1 item** — `OrderEntity.Create(...)` lança `DomainException` se a lista vier vazia. Não existe construtor público que crie um pedido sem itens.
- **`Quantity` e `UnitPrice` devem ser maiores que zero** — validado no construtor de `OrderItemEntity`.
- **Apenas pedidos `Pending` podem ser cancelados** — `OrderEntity.Cancel()` lança `DomainException` se o status não for `Pending`.
- **`TotalAmount` é calculado no domínio** — propriedade computada `OrderEntity.TotalAmount = Σ (UnitPrice * Quantity)`. A camada de aplicação apenas lê o valor (nunca calcula).

> O `FluentValidation` nos commands continua existindo para devolver `400` com mensagens por campo, mas é uma **segunda linha** de feedback — a garantia real está no domínio.

---

## Stack

| Item | Tecnologia |
|------|-----------|
| Framework | .NET 10 (ASP.NET Core – **Controllers**) |
| Arquitetura | Clean Architecture (Domain, Application, Infrastructure, API) |
| CQRS | MediatR (commands e queries separados) |
| Persistência | Entity Framework Core + SQLite (migrations automáticas no startup) |
| Autenticação | JWT Bearer (usuário fixo em memória) |
| Validação | FluentValidation + pipeline behavior no MediatR |
| Logging | Serilog + pipeline behavior do MediatR (loga cada command/query com tempo de execução) |
| Observabilidade | OpenTelemetry (traces + metrics) com export para console |
| Testes | xUnit + Moq (unitários) + WebApplicationFactory (integração) |
| Análise estática | SonarQube (via docker-compose, profile `sonar`) |
| Docs | Swagger / OpenAPI |
| Containers | Docker + docker-compose |

### Por que Controllers e não Minimal API?

Optei por **Controllers**. Como a aplicação segue CQRS, cada endpoint praticamente só repassa o request para o MediatR — então a quantidade de "código de encanamento" é parecida nas duas abordagens. Nesse cenário os Controllers se pagam por:

- agrupamento natural por recurso (`AuthController`, `OrdersController`), o que escala melhor conforme a API cresce;
- atributos declarativos (`[Authorize]`, `[ProducesResponseType]`, rotas) que deixam a intenção explícita e alimentam bem o Swagger;
- familiaridade da maior parte dos times com o padrão.

Minimal API seria uma escolha igualmente válida para algo menor; aqui a previsibilidade pesou mais.

---

## Estrutura do projeto

```
Ecommerce.slnx
├── src
│   ├── Ecommerce.Domain          # Entidades e regras de negócio (sem dependências externas)
│   ├── Ecommerce.Application      # CQRS (commands/queries), DTOs, interfaces, validators, behaviors
│   ├── Ecommerce.Infrastructure   # EF Core, repositórios, JWT, configuração de DI
│   └── Ecommerce.Api              # Controllers, middleware de erros, Program.cs
└── tests
    ├── Ecommerce.Application.Tests   # Testes unitários (handlers + regras de domínio)
    └── Ecommerce.Api.IntegrationTests # Testes de integração (WebApplicationFactory)
```

A regra de dependência aponta sempre para dentro: `Api → Infrastructure → Application → Domain`. O `Domain` não conhece ninguém e define os **contratos de persistência** (em `Domain/Repositories`); a `Application` define as demais abstrações de serviço (ex.: `IIdentityService`). A `Infrastructure` implementa tudo (inversão de dependência).

### Repositórios (read/write) + Unit of Work

A persistência é separada por responsabilidade, em vez de um repositório genérico que também faz `SaveChanges`:

- **`IUnitOfWork`** — expõe apenas `SaveChangesAsync` (o commit da transação).
- **`IOrderReadRepository`** — operações de leitura (`GetByIdAsync`, `GetPagedAsync`, `CountAsync`), sem `SaveChanges`. Usado pelos **query handlers**.
- **`IOrderWriteRepository : IUnitOfWork`** — operações de escrita (`AddAsync`, `Update`) + o commit herdado da `IUnitOfWork`. Usado pelos **command handlers**.

Assim cada handler injeta **uma única** interface: o `commit` viaja junto do repositório de escrita, sem precisar injetar `IUnitOfWork` e o repositório separadamente. As duas implementações (`OrderReadRepository`/`OrderWriteRepository`) compartilham o mesmo `DbContext` (scoped), então a leitura usa `AsNoTracking` e a escrita trabalha com entidades rastreadas.

---

## Como rodar localmente

Pré-requisitos: [.NET SDK 10](https://dotnet.microsoft.com/download).

```bash
# na raiz do repositório
dotnet restore
dotnet run --project src/Ecommerce.Api
```

As migrations são aplicadas automaticamente na inicialização (cria o arquivo `ecommerce.db`).

A API sobe por padrão em `http://localhost:5xxx` (a porta exata aparece no console). O Swagger fica em:

```
http://localhost:<porta>/swagger
```

### Testes

```bash
dotnet test
```

Inclui **testes unitários** (`Ecommerce.Application.Tests` — handlers e regras de domínio) e **testes de integração** (`Ecommerce.Api.IntegrationTests`), que sobem a API inteira em memória com `WebApplicationFactory` e um SQLite isolado por execução, exercitando o fluxo real (login → criar pedido → consultar).

---

## Observabilidade

### Logging (Serilog + MediatR)

O logging usa **Serilog** (sink de console). Além do log de requisições HTTP (`UseSerilogRequestLogging`), há um **pipeline behavior** no MediatR (`LoggingBehavior`) que registra **toda command/query com o tempo de execução**:

```
[11:36:14 INF] Handling CreateOrderCommand
[11:36:14 INF] Handled CreateOrderCommand in 175ms
```

O payload completo do request/response é logado apenas em nível `Debug`, para não vazar dados sensíveis (senha/token) no nível padrão.

### Tracing/Metrics (OpenTelemetry)

**OpenTelemetry** instrumenta a ASP.NET Core e exporta **traces e métricas para o console** (configurável para OTLP em produção). Cada requisição gera um `Activity` (com `service.name`, `http.route`, status, duração) e métricas como `http.server.request.duration`.

---

## Análise estática (SonarQube)

O `docker-compose.yml` traz um SonarQube (+ PostgreSQL) sob o profile `sonar` (opt-in, não sobe junto com a API):

```bash
# 1) sobe o SonarQube (http://localhost:9000, login inicial admin/admin)
docker compose --profile sonar up -d sonarqube

# 2) gera um token em My Account > Security e roda o scanner
dotnet tool install --global dotnet-sonarscanner
dotnet sonarscanner begin /k:"Ecommerce" /d:sonar.host.url="http://localhost:9000" /d:sonar.token="<TOKEN>"
dotnet build Ecommerce.slnx
dotnet sonarscanner end /d:sonar.token="<TOKEN>"
```

---

## Como rodar com Docker

```bash
docker compose up --build
```

A API fica disponível em **http://localhost:8080** e o Swagger em **http://localhost:8080/swagger**.

O banco SQLite é gravado em um volume nomeado (`ecommerce-data`), então os dados persistem entre execuções. As migrations rodam sozinhas no startup do container.

---

## Autenticação

Há um usuário fixo (configurável em `appsettings.json`, seção `Auth`):

| Usuário | Senha |
|----------------------|-------------|
| `dev@martech.com` | `Senha@123` |

Fluxo:

1. `POST /auth/login` com as credenciais → recebe um `accessToken` (JWT).
2. Enviar o token nas rotas de pedidos (todas exigem auth) no header: `Authorization: Bearer <token>`.

No Swagger, use o botão **Authorize** e cole `Bearer <token>`.

---

## Endpoints

| Método | Rota | Autenticação | Descrição |
|--------|------|--------------|-----------|
| POST | `/auth/login` | — | Retorna JWT. Usuário fixo: `dev@martech.com` / `Senha@123` |
| POST | `/api/orders` | **JWT** | Cria um novo pedido (com itens), status inicial `Pending` |
| GET | `/api/orders` | **JWT** | Lista pedidos com paginação: `?page=1&pageSize=10` |
| GET | `/api/orders/{id}` | **JWT** | Retorna pedido por ID (com itens) |
| PATCH | `/api/orders/{id}/cancel` | **JWT** | Cancela um pedido (→ `Cancelled`) |

### Exemplo rápido (curl)

```bash
# 1) login
TOKEN=$(curl -s -X POST http://localhost:8080/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"dev@martech.com","password":"Senha@123"}' | jq -r .accessToken)

# 2) criar pedido
ORDER=$(curl -s -X POST http://localhost:8080/api/orders \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"customerId":"11111111-1111-1111-1111-111111111111","items":[{"productName":"Keyboard","quantity":2,"unitPrice":100.0},{"productName":"Mouse","quantity":1,"unitPrice":50.0}]}')
ORDER_ID=$(echo "$ORDER" | jq -r .id)

# 3) listar com paginação (requer auth)
curl "http://localhost:8080/api/orders?page=1&pageSize=10" \
  -H "Authorization: Bearer $TOKEN"

# 4) cancelar o pedido
curl -X PATCH "http://localhost:8080/api/orders/$ORDER_ID/cancel" \
  -H "Authorization: Bearer $TOKEN"
```

---

## Tratamento de erros

Um middleware central (`ExceptionHandlingMiddleware`) traduz as exceções para HTTP:

| Exceção | Status |
|---------|--------|
| `ValidationException` (FluentValidation) | 400 + dicionário de erros por campo |
| `DomainException` | 400 |
| `NotFoundException` | 404 |
| `UnauthorizedException` | 401 |
| Demais | 500 |

---

## Observações

- A `SecretKey` do JWT e o usuário fixo estão no `appsettings.json` apenas por conveniência do teste. Em produção viriam de variáveis de ambiente / secret manager e o usuário de um banco de dados.
- O `appsettings.json` usa SQLite por padrão; no Docker a connection string é sobrescrita por variável de ambiente para apontar para o volume.
