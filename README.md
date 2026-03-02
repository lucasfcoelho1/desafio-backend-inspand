# Documentação da Implementação

> **Nota**: Apenas o **backend** foi implementado. O frontend permanece como esqueleto/placeholder.

## Stack

- **.NET 10** com Clean Architecture (Domain, Application, Infrastructure, WebAPI)
- **Entity Framework Core 10** + SQL Server
- **MediatR** (CQRS)
- **FluentValidation**

## Testes
 - xUnit
 - NSubistitute
 - FluentAssertions
 - Faker.Net

## Como Rodar

### 1. Banco de dados (Docker)
```bash
cd back
docker-compose up -d
```

### 2. Backend
```bash
cd back
dotnet restore
dotnet build
cd src/WebAPI
dotnet run
```

API disponível em: `http://localhost:5015`
Swagger UI: [http://localhost:5015/swagger/index.html](http://localhost:5015/swagger/index.html)

#### Exemplos de requisição (curl)

**Listar livros (com paginação)**
`GET /api/v1/books?page=1&pageSize=10`
```bash
curl -X GET "http://localhost:5015/api/v1/books?page=1&pageSize=10"
```
*Resposta esperada (200):*
```json
{
  "items": [
    {
      "id": 1,
      "title": "Título do Livro",
      "author": "Nome do Autor",
      "description": "Descrição do livro.",
      "createdDate": "2025-03-02T19:00:00Z",
      "lastUpdatedDate": null
    }
  ],
  "page": 1,
  "pageSize": 10,
  "totalCount": 1,
  "totalPages": 1
}
```

**Obter livro por ID**
`GET /api/v1/books/{id}`
```bash
curl -X GET "http://localhost:5015/api/v1/books/1"
```
*Resposta esperada (200):*
```json
{
  "id": 1,
  "title": "Título do Livro",
  "author": "Nome do Autor",
  "description": "Descrição do livro.",
  "createdDate": "2025-03-02T19:00:00Z",
  "lastUpdatedDate": null
}
```
*404* se o livro não existir.

**Criar livro**
`POST /api/v1/books`
```bash
curl -X POST "http://localhost:5015/api/v1/books" \
  -H "Content-Type: application/json" \
  -d '{"title":"Dom Quixote de La Mancha","author":"Miguel de Cervantes","description":"Clássico da literatura espanhola sobre as aventuras do cavaleiro da triste figura."}'
```
*Resposta esperada (201):* mesmo formato de `BookResponse` acima.
*400* em validação (título/autor/descrição inválidos).
*409* se o título já existir.

**Atualizar livro**
`PUT /api/v1/books/{id}`
```bash
curl -X PUT "http://localhost:5015/api/v1/books/1" \
  -H "Content-Type: application/json" \
  -d '{"title":"Dom Quixote de La Mancha","author":"Miguel de Cervantes","description":"Descrição atualizada do livro."}'
```
*Resposta esperada (200):* `BookResponse` atualizado.
*400* em validação. *404* se não existir. *409* se outro livro já tiver o título.

**Excluir livro**
`DELETE /api/v1/books/{id}`
```bash
curl -X DELETE "http://localhost:5015/api/v1/books/1"
```
*Resposta esperada (204):* sem corpo.
*404* se o livro não existir.

---

## O Que Foi Implementado

| Requisito | Implementação |
|-----------|----------------|
| CRUD de livros | Endpoints REST em `BookController` |
| Paginação na listagem | `GetBooksQuery` com `page` e `pageSize` |
| Validação (título 10–100, autor 10–100, descrição ≤1024) | FluentValidation em `CreateBookValidator` e `UpdateBookValidator` |
| Títulos duplicados | `DuplicateBookTitleException` + checagem em Create/Update |
| Evento de domínio ao criar livro | `BookCreatedEvent` → `BookCreatedEventHandler` (envio simulado para developers@inspand.com.br) |

---

## Decisões e Raciocínio

### 1. Validação em duas camadas
- **Application (FluentValidation)**: valida requests antes de chegar ao handler; mensagens claras e retorno HTTP 400.
- **Domain (Book)**: validação no construtor/`Update` para garantir invariantes; exceção se regras forem violadas internamente.

### 2. Título duplicado como exceção de domínio
- `DuplicateBookTitleException` na camada Application.
- Checagem no handler (não no repositório) para manter regra de negócio explícita.
- Middleware retorna HTTP 409 (Conflict) com mensagem específica.

### 3. Eventos de domínio via MediatR
- `Book.Create()` adiciona `BookCreatedEvent` à lista de eventos da entidade.
- `SqlDbContext.SaveChangesAsync` dispara os eventos após o commit.
- `DomainEventHandler` publica via MediatR; `BookCreatedEventHandler` consome e chama `IEmailService` (mock).

### 4. Middleware de exceções
- Tratamento centralizado: `ValidationException` → 400, `DuplicateBookTitleException` → 409, genéricas → 500.
- Respostas em formato ProblemDetails (RFC 7807).

### 5. CQRS com MediatR
- Queries e Commands separados; handlers focados em uma responsabilidade.
- Pipeline de validação (`ValidationBehavior`) executa antes dos handlers.

### 6. Paginação
- `PagedResult<T>` com `Items`, `Page`, `PageSize`, `TotalCount`, `TotalPages`.
- Reutilizável para outras entidades.

---

## Melhorias Futuras

- **Remover lógicas de validação duplicada**: Unificar regras entre Domain (Book) e Application (CreateBookValidator/UpdateBookValidator) para evitar redundância e divergência.
- **Tornar IEmailService assíncrono**: Alterar `SendEmail` para `SendEmailAsync` e retornar `Task`, permitindo operações I/O não bloqueantes.
- **Frontend**: Implementar UI completa (Vue 3) com listagem, formulários de criação/edição e exclusão de livros.
- **Busca e filtros**: Adicionar query params para filtrar por título/autor na listagem.
- **Cache**: Cache de leitura para `GetBooks` e `GetBookById` (ex.: Redis ou in-memory) em cenários de alta carga.
- **Autenticação**: Proteger endpoints com JWT ou OAuth para cenários multi-usuário.
- **Testes de integração**: Testes E2E dos endpoints via `WebApplicationFactory`.
