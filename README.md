# Dotnet Bookstore API

API REST em ASP.NET Core para cadastro e consulta de livros. O projeto centraliza operações de criação, busca, atualização e exclusão de registros em uma base SQLite.

**Público-alvo:** desenvolvedores e contribuidores.

## Funcionalidades

- Cadastro de livros.
- Consulta de todos os livros com filtros por título, autor, gênero e faixa de preço.
- Consulta de um livro pelo identificador.
- Atualização dos dados de um livro.
- Exclusão de um livro.
- Validação dos campos de título, autor, gênero, preço e estoque.
- Respostas de erro padronizadas por meio de `ResponseErrorJson`.
- Documentação OpenAPI e interface Scalar disponíveis no ambiente de desenvolvimento.

## Arquitetura

```text
DotnetBookstoreApi.slnx
DotnetBookstoreApi.Api/
├── Communication/
│   ├── Requests/          # Contratos de entrada
│   └── Responses/         # Contratos de saída e erros
├── Controllers/          # Endpoints HTTP
├── Data/                 # DbContext e configuração do EF Core
├── Entities/             # Entidade Book
├── Enums/                # Gêneros de livros
├── Exceptions/           # Exceções da aplicação
├── Filters/              # Tratamento global de exceções
├── Migrations/           # Migrações do Entity Framework Core
├── Services/             # Regras de aplicação
└── Validators/           # Validações com FluentValidation
```

O projeto usa .NET 10, ASP.NET Core MVC, Entity Framework Core com SQLite e FluentValidation.

## Pré-requisitos

- .NET SDK 10.
- Acesso ao diretório do projeto para criação do arquivo SQLite.

## Instalação

1. Clone o repositório:

```bash
git clone https://github.com/PabloXT14/dotnet-bookstore-api.git
cd dotnet-bookstore-api
```

2. Restaure as dependências e compile:

```bash
dotnet restore DotnetBookstoreApi.slnx
dotnet build DotnetBookstoreApi.slnx
```

## Configuração

A configuração atual é feita por `appsettings.json` e pelas variáveis de ambiente do ASP.NET Core.

| Variável/chave | Obrigatória | Exemplo | Descrição |
|---|---:|---|---|
| `ConnectionStrings:DefaultConnection` | Sim | `Data Source=bookstore.db` | Caminho da base SQLite usada pelo Entity Framework Core. |
| `ASPNETCORE_ENVIRONMENT` | Não | `Development` | Define o ambiente. Nos perfis HTTP e HTTPS do projeto, o valor é `Development`. |
| `Logging:LogLevel:Default` | Não | `Information` | Define o nível padrão de log. |
| `AllowedHosts` | Não | `*` | Lista de hosts permitidos pela aplicação. |

Não há `.env.example` no repositório. As demais variáveis de ambiente não estão documentadas no projeto.

<!-- TODO: Documentar o nome das variáveis de ambiente usadas para sobrescrever a conexão SQLite, caso sejam adotadas. -->

## Como executar

### Desenvolvimento

Com o perfil HTTP:

```bash
dotnet run --project DotnetBookstoreApi.Api/DotnetBookstoreApi.Api.csproj --launch-profile http
```

URLs confirmadas em `launchSettings.json`:

- API HTTP: `http://localhost:5247`
- API HTTPS: `https://localhost:7217`
- Interface Scalar em desenvolvimento: `http://localhost:5247/scalar`

O perfil HTTPS também disponibiliza HTTP em `http://localhost:5247`.

### Build

```bash
dotnet build DotnetBookstoreApi.slnx
```

### Testes

Não há projeto de testes neste repositório.

<!-- TODO: Adicionar o comando de testes após a criação de um projeto de testes. -->

### Lint ou análise estática

Não há configuração de lint ou comando dedicado no repositório.

<!-- TODO: Definir e documentar o comando de análise estática, caso seja adotado. -->

### Migração do banco

O projeto contém migrações em `DotnetBookstoreApi.Api/Migrations`, mas não executa migrações automaticamente durante a inicialização.

<!-- TODO: Documentar o processo suportado para aplicar migrações, incluindo a ferramenta dotnet-ef e o comando oficial do projeto. -->

## Endpoints

Todas as rotas usam o prefixo `/api/books`.

| Método | Rota | Descrição | Respostas confirmadas |
|---|---|---|---|
| `POST` | `/api/books` | Cria um livro | `201`, `400`, `409` |
| `GET` | `/api/books` | Lista livros com filtros opcionais | `200` |
| `GET` | `/api/books/{id}` | Obtém um livro por GUID | `200`, `404` |
| `PUT` | `/api/books/{id}` | Atualiza um livro por GUID | `204`, `400`, `404` |
| `DELETE` | `/api/books/{id}` | Remove um livro por GUID | `204`, `404` |

### Gêneros confirmados

Os gêneros são representados pelo enum `BookGenre`:

```text
0  Fiction
1  Romance
2  Mystery
3  Fantasy
4  Horror
5  ScienceFiction
6  Biography
7  History
8  SelfHelp
```

Sem configuração adicional de serialização de enums no projeto, os exemplos abaixo usam os valores numéricos.

## Exemplos de uso

### Criar um livro

```bash
curl --request POST \
  --url http://localhost:5247/api/books \
  --header 'Content-Type: application/json' \
  --data '{
    "title": "Clean Code",
    "author": "Robert C. Martin",
    "genre": 0,
    "price": 89.90,
    "stock": 10
  }'
```

Resposta `201`:

```json
{
  "id": "00000000-0000-0000-0000-000000000000"
}
```

O GUID mostrado acima é apenas ilustrativo; a API gera um GUID real.

### Filtrar livros

Os parâmetros de filtro são opcionais:

```bash
curl --request GET \
  --url 'http://localhost:5247/api/books?title=Clean&author=Martin&genre=0&minPrice=50&maxPrice=100'
```

### Obter um livro

```bash
curl --request GET \
  --url http://localhost:5247/api/books/00000000-0000-0000-0000-000000000000
```

Resposta `200`:

```json
{
  "id": "00000000-0000-0000-0000-000000000000",
  "title": "Clean Code",
  "author": "Robert C. Martin",
  "genre": 0,
  "price": 89.90,
  "stock": 10,
  "createdAt": "2026-01-01T00:00:00",
  "updatedAt": "2026-01-01T00:00:00"
}
```

Os valores de data acima são ilustrativos.

### Atualizar um livro

```bash
curl --request PUT \
  --url http://localhost:5247/api/books/00000000-0000-0000-0000-000000000000 \
  --header 'Content-Type: application/json' \
  --data '{
    "title": "Clean Code",
    "author": "Robert C. Martin",
    "genre": 0,
    "price": 79.90,
    "stock": 8
  }'
```

Resposta: `204 No Content`.

### Excluir um livro

```bash
curl --request DELETE \
  --url http://localhost:5247/api/books/00000000-0000-0000-0000-000000000000
```

Resposta: `204 No Content`.

## Regras de validação

Criação e atualização aplicam as mesmas regras:

- `title`: obrigatório, entre 2 e 120 caracteres.
- `author`: obrigatório, entre 2 e 120 caracteres.
- `genre`: deve ser um valor válido de `BookGenre`.
- `price`: não pode ser negativo.
- `stock`: não pode ser negativo.

A combinação de `title` e `author` deve ser única.

Exemplo de resposta de erro:

```json
{
  "errors": [
    "Title must be at least 2 characters long.",
    "Price cannot be negative."
  ]
}
```

## Troubleshooting

### Retorno `400 Bad Request`

Confira as regras de validação do payload. A resposta contém uma lista de mensagens em `errors`.

### Retorno `404 Not Found`

O GUID informado não corresponde a um livro existente.

### Retorno `409 Conflict`

Já existe um livro com a mesma combinação de `title` e `author`.

### Retorno `500 Internal Server Error`

A exceção não foi uma das exceções tratadas pela aplicação. A resposta padrão usa:

```json
{
  "errors": [
    "An unexpected error occurred."
  ]
}
```

### Banco SQLite não possui o esquema esperado

As migrações existem em `DotnetBookstoreApi.Api/Migrations`, mas não há instrução automática de aplicação na inicialização.

<!-- TODO: Confirmar e documentar o procedimento esperado para criar ou atualizar o banco SQLite. -->

## Licença

<!-- TODO: Definir a licença do projeto e adicionar o arquivo LICENSE correspondente. -->

## Roadmap

Não há um roadmap oficial versionado no repositório.

Os itens abaixo são **hipotéticos** e não representam compromissos:

- Adicionar testes automatizados.
- Documentar e automatizar a aplicação de migrações.
- Definir uma licença.
- Adicionar autenticação e autorização.
- Adicionar paginação aos endpoints de listagem.
- Adicionar suporte a containers.

## Como contribuir

Não há um arquivo `CONTRIBUTING.md` ou processo específico definido no repositório.

Para propor uma alteração:

1. Crie uma branch a partir da branch atual.
2. Faça alterações pequenas e relacionadas.
3. Execute `dotnet build DotnetBookstoreApi.slnx`.
4. Abra um Pull Request descrevendo o problema, a solução e como validar.
