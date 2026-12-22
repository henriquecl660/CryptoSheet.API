## Índice
- [Visão geral](#visão-geral)
- [Visão geral](#visão-geral)
- [Principais bibliotecas utilizadas](#principais-bibliotecas-utilizadas)
  - [Fazer login](#fazer-login)
- [Controller User](#controller-user)
  - [Criar Usuário](#criar-usuário)
  - [Resgatar Usuário](#resgatar-usuário)
  - [Deletar dados do Usuário](#deletar-dados-do-usuário)
  - [Alterar dados do Usuário](#alterar-dados-do-usuário)
  - [Trocar senha do Usuário](#trocar-senha-do-usuário)
- [Controller Transaction](#controller-transaction)
  - [Criar Transações](#criar-transações)
  - [Trazer Transações](#trazer-transações)
  - [Trazer informações sobre transações](#trazer-informações-sobre-transações)

# Visão Geral

- A arquitetura dessa api é dividida em projetos de aplicação, comunicação, domínio e exceções.
- Essa api possui projetos para testes unitários e testes de integração automatizados.
  - Os testes de integração criam um novo banco com docker usando Testcontainers (https://testcontainers.com/) 

# CryptoSheet API V 1.0

API REST para criar fazer login, realizar transações e trocar senha de usuários.

- **Base URL (Desenvolvimento):** `https://localhost:7215`
- **Autenticação:** `Authorization: Bearer <token>

## Principais bibliotecas utilizadas
- FluentValidation
- FluentMigrattor
- Mapster
- OpenApi
- Scalar
- GrapeCity.Documents.Excel
- EntityFramework

* Banco de dados utilizado: SQLServer

## Controller Login

## Fazer login

`POST /Login`

Realiza login na API

### Headers

| Nome | Tipo | Obrigatório | Descrição |
| :--- | :--- | :--- | :--- |
| `Authorization` | `string` | Não | Token Bearer JWT |
| `Content-Type` | `string` | Sim | `application/json` |

### Parâmetros de consulta (Query)

| Nome | Tipo | Obrigatório | Descrição |
| :--- | :--- | :--- | :--- |
| `name` | `string` | Sim | Nome de usuário |
| `password` | `string` | Sim | Senha do usuário |

### Exemplo de requisição (C# HttpClient)

````
using var client = new HttpClient();

var request = new HttpRequestMessage(HttpMethod.Post, "https://localhost:7215/Login");
request.Content = new StringContent(
"""
{
  "name": "",
  "password": ""
}
""",
System.Text.Encoding.UTF8, "application/json");

using var response = await client.SendAsync(request);
````

### Respostas

| Status | Significado | Quando ocorre |
| :--- | :--- | :--- |
| `200` | OK | Login realizado com sucesso |

#### Exemplo de resposta (`200 OK`)

```json
{
  "name": "string",
  "tokens": {
    "accessToken": "string",
    "refreshToken": "string"
  },
  "uuid": "123e4567-e89b-12d3-a456-426614174000"
}
```

## Controller User

## Criar Usuário

`POST /User`

Cria um usuário na API

### Headers

| Nome | Tipo | Obrigatório | Descrição |
| :--- | :--- | :--- | :--- |
| `Authorization` | `string` | Não | Token Bearer JWT |
| `Content-Type` | `string` | Sim | `application/json` |

### Parâmetros de consulta (JSON)

| Nome | Tipo | Obrigatório | Descrição |
| :--- | :--- | :--- | :--- |
| `name` | `string` | Sim | Nome de usuário |
| `password` | `string` | Sim | Senha do usuário |

### Exemplo de requisição (C# HttpClient)

````
using var client = new HttpClient();

var request = new HttpRequestMessage(HttpMethod.Post, "https://localhost:7215/User");
request.Content = new StringContent(
"""
{
  "name": "",
  "password": "",
  "birthDate": ""
}
""",
System.Text.Encoding.UTF8, "application/json");

using var response = await client.SendAsync(request);
````

### Respostas

| Status | Significado | Quando ocorre |
| :--- | :--- | :--- |
| `201` | Created | Usuário criado com sucesso |

#### Exemplo de resposta (`201 CREATED`)

```json
{
  "name": "string",
  "tokens": {
    "accessToken": "string",
    "refreshToken": "string"
  }
}
```

## Resgatar Usuário

`Get /User`

Solicita as informações de um usuário na API

### Headers

| Nome | Tipo | Obrigatório | Descrição |
| :--- | :--- | :--- | :--- |
| `Authorization` | `string` | Sim | Token Bearer JWT |
| `Content-Type` | `string` | Sim | `application/json` |

### Parâmetros de consulta (Query)

| Nome | Tipo | Obrigatório | Descrição |
| :--- | :--- | :--- | :--- |
| `userIdentifier` | `string - uuid` | Sim | Identificador (ID) |

### Exemplo de requisição (C# HttpClient)

````
using var client = new HttpClient();

var request = new HttpRequestMessage(HttpMethod.Get, "https://localhost:7215/User");

using var response = await client.SendAsync(request);
````

### Respostas

| Status | Significado | Quando ocorre |
| :--- | :--- | :--- |
| `201` | OK | Dados do usuário resgatados com sucesso |

#### Exemplo de resposta (`200 OK`)

```json
{
  "name": "string",
  "birthDate": "2026-12-22T18:48:06.716Z"
}
```

## Alterar dados do Usuário

`Put /User`

Envia os dados necessários para alteração do usuário

### Headers

| Nome | Tipo | Obrigatório | Descrição |
| :--- | :--- | :--- | :--- |
| `Authorization` | `string` | Sim | Token Bearer JWT |
| `Content-Type` | `string` | Sim | `application/json` |

### Parâmetros de consulta (JSON)

| Nome | Tipo | Obrigatório | Descrição |
| :--- | :--- | :--- | :--- |
| `name` | `string` | Sim | Nome do usuario |
| `userIdentifier` | `string - uuid` | Sim | Identificador (ID) |

### Exemplo de requisição (C# HttpClient)

````
using var client = new HttpClient();

var request = new HttpRequestMessage(HttpMethod.Put, "https://localhost:7215/User");
request.Content = new StringContent(
"""
{
  "userIdentifier": "",
  "name": ""
}
""",
System.Text.Encoding.UTF8, "application/json");

using var response = await client.SendAsync(request);
````

### Respostas

| Status | Significado | Quando ocorre |
| :--- | :--- | :--- |
| `204` | No Content | Ocorre quando a alteração funciona |
| `400` | Bad Request | Ocorre quando alguns do paramêtros da consulta é enviado de forma errada |

#### Exemplo de resposta (`400 Bad Request`)

```json
{
  "errors": [
    "string"
  ]
}
```

## Deletar dados do Usuário

`Delete /User`

Deleta todas as informações referentes aos usuário

### Headers

| Nome | Tipo | Obrigatório | Descrição |
| :--- | :--- | :--- | :--- |
| `Authorization` | `string` | Sim | Token Bearer JWT |
| `Content-Type` | `string` | Sim | `application/json` |

### Parâmetros de consulta (JSON)

| Nome | Tipo | Obrigatório | Descrição |
| :--- | :--- | :--- | :--- |
| `userIdentifier` | `string - uuid` | Sim | Identificador (ID) |

### Exemplo de requisição (C# HttpClient)

````
using var client = new HttpClient();

var request = new HttpRequestMessage(HttpMethod.Delete, "https://localhost:7215/User");

using var response = await client.SendAsync(request);
````

### Respostas

| Status | Significado | Quando ocorre |
| :--- | :--- | :--- |
| `204` | No Content | Ocorre quando a exclusão funciona |

## Trocar senha do usuário

`PUT /User/ChangePassword`

Altera a senha do usuário

### Headers

| Nome | Tipo | Obrigatório | Descrição |
| :--- | :--- | :--- | :--- |
| `Authorization` | `string` | Sim | Token Bearer JWT |
| `Content-Type` | `string` | Sim | `application/json` |

### Parâmetros de consulta (JSON)

| Nome | Tipo | Obrigatório | Descrição |
| :--- | :--- | :--- | :--- |
| `userIdentifier` | `string - uuid` | Sim | Identificador (ID) |
| `newPassword` | `string` | Sim | Nova senha do usuário |
| `password` | `string` | Sim | Senha do usuário |

### Exemplo de requisição (C# HttpClient)

````
using var client = new HttpClient();

var request = new HttpRequestMessage(HttpMethod.Put, "https://localhost:7215/User/ChangePassword");
request.Content = new StringContent(
"""
{
  "userIdentifier": "",
  "password": "",
  "newPassword": ""
}
""",
System.Text.Encoding.UTF8, "application/json");

using var response = await client.SendAsync(request);
````

### Respostas

| Status | Significado | Quando ocorre |
| :--- | :--- | :--- |
| `204` | No Content | Ocorre quando a alteração funciona |
| `400` | Bad Request | Ocorre quando alguns do paramêtros da consulta é enviado de forma errada |

#### Exemplo de resposta (`400 Bad Request`)

```json
{
  "errors": [
    "string"
  ]
}
```
## Controller Transaction

## Criar Transações

`POST /Transaction`

Faz o upload de um arquivo de transação formato excel (Com excessção de .csv)

### Headers

| Nome | Tipo | Obrigatório | Descrição |
| :--- | :--- | :--- | :--- |
| `Authorization` | `string` | SIM | Token Bearer JWT |
| `Accept` | `text/plain, application/json, text/json` | SIM | Formatos permitidos |
| `Content-Type` | `multipart/form-data` | Sim | `Arquivos em forma de formulário` |

### Parâmetros de consulta (Multipart Form)

| Nome | Tipo | Obrigatório | Descrição |
| :--- | :--- | :--- | :--- |
| `YearMonth` | `string` | Sim | Ano e mês da transações contidas no arquivo |
| `UserGuid` | `string - uuid` | Sim | Idenficador do usuário (Id) |
| `file` | `string - IFormFile` | Sim | Arquivo com as transações |

### Exemplo de requisição (C# HttpClient)

````
using var client = new HttpClient();

var request = new HttpRequestMessage(HttpMethod.Post, "https://localhost:7215/Transaction");
var content = new MultipartFormDataContent();
content.Add(new StringContent(""), "YearMonth");
content.Add(new StringContent(""), "UserGuid");
content.Add(new StringContent("@filename"), "file");
request.Content = content;

using var response = await client.SendAsync(request);
````

### Respostas

| Status | Significado | Quando ocorre |
| :--- | :--- | :--- |
| `201` | Created | Ocorre quando as transações dos arquivos inseridos foi criado na base de dados |
| `400` | Bad Request | Ocorre quando alguns do paramêtros da consulta é enviado de forma errada |

`GET /Transaction`
## Trazer Transações

Traz as transações contidas no periodo solicitado

### Headers

| Nome | Tipo | Obrigatório | Descrição |
| :--- | :--- | :--- | :--- |
| `Authorization` | `string` | Sim | Token Bearer JWT |
| `Content-Type` | `string` | Sim | `application/json` |

### Parâmetros de consulta (Query)

| Nome | Tipo | Obrigatório | Descrição |
| :--- | :--- | :--- | :--- |
| `userIdentifier` | `string - uuid` | Sim | Identificador (ID) |
| `year` | `string` | Sim | ano das transações |
| `month` | `string` | Sim | mês das transações |

### Exemplo de requisição (C# HttpClient)

````
using var client = new HttpClient();

var request = new HttpRequestMessage(HttpMethod.Get, "https://localhost:7215/Transaction");

using var response = await client.SendAsync(request);
````

### Respostas

| Status | Significado | Quando ocorre |
| :--- | :--- | :--- |
| `200` | Ok | Ocorre quando a requisição foi executada com sucesso |

#### Exemplo de resposta (`200 OK`)

```json
{
  "name": "string",
  "birthDate": "2026-12-22T18:48:06.716Z"
}
```

`GET /Transaction/PostDashboard`
## Trazer informações sobre transações
Traz informações sobre as transações de um determinado período

### Headers

| Nome | Tipo | Obrigatório | Descrição |
| :--- | :--- | :--- | :--- |
| `Authorization` | `string` | Sim | Token Bearer JWT |
| `Content-Type` | `string` | Sim | `application/json` |

### Parâmetros de consulta (JSON)

| Nome | Tipo | Obrigatório | Descrição |
| :--- | :--- | :--- | :--- |
| `userGuid` | `string - uuid` | Sim | Identificador (ID) |
| `year` | `string` | Sim | ano das transações |
| `month` | `string` | Sim | mês das transações |

### Exemplo de requisição (C# HttpClient)

````
using var client = new HttpClient();

var request = new HttpRequestMessage(HttpMethod.Post, "https://localhost:7215/Transaction/PostDashboard");
request.Content = new StringContent(
"""
{
  "userGuid": "",
  "year": "",
  "month": ""
}
""",
System.Text.Encoding.UTF8, "application/json");

using var response = await client.SendAsync(request);
````

### Respostas

| Status | Significado | Quando ocorre |
| :--- | :--- | :--- |
| `200` | Ok | Ocorre quando a requisição foi executada com sucesso |

#### Exemplo de resposta (`200 OK`)

```json
{
  "profit": 1,
  "gainQty": 1,
  "lossQty": 1,
  "longQty": 1,
  "shortQty": 1
}
```

