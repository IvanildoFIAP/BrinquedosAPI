# 🧸 Brinquedos API – FIAP TDS Checkpoint 4

> **Disciplina:** Programação de API com BD, Swagger e Testes Unitários  
> **Professor:** Dr. Marcel Stefan Wagner  
> **Curso:** Tecnologia em Análise e Desenvolvimento de Sistemas (TDS) – FIAP  

---

## 👥 Integrantes do Grupo

| Nome | RM |
|------|----|
| Ivanildo Alfredo da Silva Filho | RM560049 |

---

## 📋 Descrição do Projeto

API REST desenvolvida em **C# com .NET 8** e **Entity Framework Core** para o gerenciamento de brinquedos infantis (para crianças de até 14 anos). A aplicação permite realizar todas as operações de **CRUD** (Create, Read, Update e Delete) sobre uma tabela de brinquedos em banco de dados SQL, com documentação interativa via **Swagger** e testes feitos via **Postman/Insomnia**.

### 🏗️ Tecnologias Utilizadas

- **C# / .NET 8**
- **ASP.NET Core Web API**
- **Entity Framework Core 8**
- **Microsoft SQL Server Express** (pode ser adaptado para Oracle ou MySQL)
- **Swagger / Swashbuckle**
- **xUnit** (Testes Unitários)
- **InMemory Database** (para testes)

---

## 🗄️ Estrutura do Banco de Dados

**Tabela:** `TDS_TB_Brinquedos`

| Coluna | Tipo | Descrição |
|--------|------|-----------|
| `Id_brinquedo` | INT (PK, Auto) | Identificador único |
| `Nome_brinquedo` | VARCHAR(100) | Nome do brinquedo |
| `Tipo_brinquedo` | VARCHAR(50) | Tipo/categoria do brinquedo |
| `Classificacao` | VARCHAR(20) | Faixa etária recomendada (ex: "3+", "6+") |
| `Tamanho` | VARCHAR(20) | Tamanho do brinquedo |
| `Preco` | DECIMAL(10,2) | Preço do brinquedo |

---

## ⚙️ Como Configurar e Executar

### 1. Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [SQL Server Express](https://www.microsoft.com/pt-br/sql-server/sql-server-downloads) (ou Oracle/MySQL)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) ou VS Code

### 2. Configurar a Connection String

No arquivo `BrinquedosAPI/appsettings.json`, altere a string de conexão conforme seu banco:

**SQL Server Express (padrão):**
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=BrinquedosDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

**Oracle:**
```json
"DefaultConnection": "User Id=SEU_USUARIO;Password=SUA_SENHA;Data Source=localhost:1521/XEPDB1;"
```

**MySQL:**
```json
"DefaultConnection": "Server=localhost;Database=BrinquedosDB;Uid=root;Pwd=sua_senha;"
```

### 3. Aplicar Migrations e Criar Banco

```bash
cd BrinquedosAPI
dotnet ef migrations add InitialCreate
dotnet ef database update
```

> O banco também é criado automaticamente ao iniciar a aplicação (`EnsureCreated`).

### 4. Executar a API

```bash
cd BrinquedosAPI
dotnet run
```

Acesse o Swagger em: **http://localhost:5000** ou **https://localhost:5001**

![Teste no Swagger ](image.png)

---

## 🔗 Endpoints da API

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/brinquedos` | Lista todos os brinquedos |
| GET | `/brinquedos/{id}` | Busca brinquedo por ID |
| POST | `/brinquedos` | Cadastra novo brinquedo |
| PUT | `/brinquedos/{id}` | Atualiza brinquedo existente |
| DELETE | `/brinquedos/{id}` | Remove brinquedo |

---

## 📦 Exemplo de JSON para Postman/Insomnia

### ➕ POST – Cadastrar Brinquedo
**URL:** `http://localhost:5000/brinquedos`  
**Método:** POST  
**Body (JSON):**

```json
{
  "nome_brinquedo": "Carrinho de Corrida Hot Wheels",
  "tipo_brinquedo": "Veículo",
  "classificacao": "3+",
  "tamanho": "Pequeno",
  "preco": 49.90
}
```

**Resposta esperada (201 Created):**
```json
{
  "id_brinquedo": 1,
  "nome_brinquedo": "Carrinho de Corrida Hot Wheels",
  "tipo_brinquedo": "Veículo",
  "classificacao": "3+",
  "tamanho": "Pequeno",
  "preco": 49.90
}
```

![POST no Insomnia](image-1.png)

---

### 📋 GET – Listar Todos
**URL:** `http://localhost:5000/brinquedos`  
**Método:** GET  

**Resposta esperada (200 OK):**
```json
[
  {
    "id_brinquedo": 1,
    "nome_brinquedo": "Carrinho de Corrida Hot Wheels",
    "tipo_brinquedo": "Veículo",
    "classificacao": "3+",
    "tamanho": "Pequeno",
    "preco": 49.90
  },
  {
    "id_brinquedo": 2,
    "nome_brinquedo": "Boneca Barbie",
    "tipo_brinquedo": "Boneca",
    "classificacao": "3+",
    "tamanho": "Médio",
    "preco": 89.90
  }
]
```

![GET no Insomnia](image-2.png)

---

### 🔍 GET por ID
**URL:** `http://localhost:5000/brinquedos/1`  
**Método:** GET  

**Resposta esperada (200 OK):**
```json
{
  "id_brinquedo": 1,
  "nome_brinquedo": "Carrinho de Corrida Hot Wheels",
  "tipo_brinquedo": "Veículo",
  "classificacao": "3+",
  "tamanho": "Pequeno",
  "preco": 49.90
}
```

---

### ✏️ PUT – Atualizar Brinquedo
**URL:** `http://localhost:5000/brinquedos/1`  
**Método:** PUT  
**Body (JSON):**

```json
{
  "nome_brinquedo": "Carrinho Turbo Hot Wheels EDIÇÃO ESPECIAL",
  "tipo_brinquedo": "Veículo",
  "classificacao": "5+",
  "tamanho": "Grande",
  "preco": 79.90
}
```

**Resposta esperada (200 OK):**
```json
{
  "id_brinquedo": 1,
  "nome_brinquedo": "Carrinho Turbo Hot Wheels EDIÇÃO ESPECIAL",
  "tipo_brinquedo": "Veículo",
  "classificacao": "5+",
  "tamanho": "Grande",
  "preco": 79.90
}
```

![PUT no Insomnia](image-3.png)

---

### 🗑️ DELETE – Remover Brinquedo
**URL:** `http://localhost:5000/brinquedos/1`  
**Método:** DELETE  

**Resposta esperada (200 OK):**
```json
{
  "message": "Brinquedo 'Carrinho Turbo Hot Wheels EDIÇÃO ESPECIAL' removido com sucesso."
}
```

![DELETE no Insomnia](image-4.png)

---

## 🧪 Testes Unitários

Os testes estão no projeto `BrinquedosAPI.Tests` e utilizam **xUnit** com banco de dados **InMemory** para isolamento.

### Executar os Testes

```bash
cd BrinquedosAPI.Tests
dotnet test
```

### Métodos de Teste Implementados

| # | Método | Anotação | Descrição |
|---|--------|----------|-----------|
| 1 | `Post_DeveCriarBrinquedo_RetornarCreated` | `[Fact]` | POST deve retornar 201 com o objeto criado |
| 2 | `GetAll_DeveRetornarTodosOsBrinquedos` | `[Fact]` | GET deve retornar lista completa do BD |
| 3 | `GetById_DeveRetornarBrinquedoCorreto` | `[Fact]` | GET por ID deve retornar o brinquedo correto |
| 4 | `GetById_IdInexistente_DeveRetornar404` | `[Fact]` | GET com ID inexistente deve retornar 404 |
| 5 | `Put_DeveAtualizarBrinquedoComSucesso` | `[Fact]` | PUT deve atualizar e persistir os novos dados |
| 6 | `Delete_DeveRemoverBrinquedoERetornarOk` | `[Fact]` | DELETE deve remover do BD e retornar 200 |
| 7 | `Brinquedo_PrecoNegativo_NaoDeveSerValido` | `[Fact]` | Preço negativo deve ser identificado como inválido |
| 8 | `Delete_IdInexistente_DeveRetornar404` | `[Fact]` | DELETE com ID inexistente deve retornar 404 |

![Testes no Visual Studio](image-5.png)

---

## 📁 Estrutura do Projeto

```
BrinquedosAPI/
├── BrinquedosAPI.sln
├── BrinquedosAPI/
│   ├── Controllers/
│   │   └── BrinquedosController.cs
│   ├── Data/
│   │   └── AppDbContext.cs
│   ├── Models/
│   │   └── Brinquedo.cs
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   ├── Program.cs
│   └── BrinquedosAPI.csproj
└── BrinquedosAPI.Tests/
    ├── BrinquedosControllerTests.cs
    └── BrinquedosAPI.Tests.csproj
```

---

## 🏛️ Arquitetura da Solução

```
Postman / Insomnia / Swagger
          ↕ HTTP / HTTPS
   BrinquedosController (ASP.NET Core)
          ↕ Entity Framework Core
      AppDbContext (DbContext)
          ↕ persist
   TDS_TB_Brinquedos (SQL Server)
```

---

## 📌 Observações

- O banco de dados é criado automaticamente na primeira execução via `EnsureCreated()`
- Para usar Oracle, adicione o pacote `Oracle.EntityFrameworkCore` e ajuste a connection string
- Para usar MySQL, adicione o pacote `Pomelo.EntityFrameworkCore.MySql` e ajuste a connection string
- Os testes usam banco **InMemory** e são completamente independentes do banco de produção
