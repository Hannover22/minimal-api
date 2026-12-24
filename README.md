# 🚀 Minimal API

API desenvolvida em **C# com ASP.NET Core Minimal API**, com o objetivo de praticar a criação de APIs REST, autenticação, autorização e integração com banco de dados.

## 🛠️ Tecnologias utilizadas

- 💜 **C#** — Linguagem de programação.
- 🌐 **ASP.NET Core Minimal API** — Desenvolvimento de endpoints REST.
- 🔐 **JWT (JSON Web Token)** — Autenticação baseada em tokens.
- 🛡️ **Role-Based Authorization** — Controle de acesso por perfis.
- 🗄️ **Entity Framework Core** — Mapeamento objeto-relacional.
- 🐬 **MySQL** — Banco de dados relacional.
- 📖 **Swagger** — Documentação e testes dos endpoints.
- 🧪 **Testes automatizados** — Validação do funcionamento da API.

## 🔐 Autenticação e autorização

O projeto implementa autenticação utilizando JWT, com geração e validação de tokens.

Também possui controle de acesso baseado em funções (*Roles*), permitindo diferenciar as permissões dos usuários:

- **Adm:** acesso às operações administrativas.
- **Editor:** acesso às operações permitidas para seu perfil.

Os endpoints protegidos exigem um token JWT válido no cabeçalho `Authorization`.

## 🚘 Funcionalidades

- Cadastro e gerenciamento de veículos.
- Cadastro e gerenciamento de administradores.
- Autenticação de administradores.
- Consulta de registros com paginação.
- Validação de dados recebidos pela API.
- Controle de permissões por perfil.

## 🏗️ Estrutura do projeto

```text
minimal-api/
│
├── Api/
│   └── Código-fonte da API
│
├── Test/
│   └── Testes automatizados
│
└── minimal-api.sln
```

## ⚙️ Como executar

### Pré-requisitos

- .NET SDK compatível com o projeto.
- MySQL instalado e configurado.

### 1️⃣ Clone o repositório

```bash
git clone https://github.com/Hannover22/minimal-api.git
```

### 2️⃣ Acesse a pasta do projeto

```bash
cd minimal-api
```

### 3️⃣ Restaure as dependências

```bash
dotnet restore
```

### 4️⃣ Execute a API

```bash
dotnet run --project Api
```

### 🧪 Executando os testes

```bash
dotnet test
```

## 🎯 Objetivo do projeto

Praticar o desenvolvimento de APIs REST com ASP.NET Core Minimal API, aplicando conceitos de autenticação JWT, autorização por perfis, persistência de dados e organização em camadas.

---

👨‍💻 Desenvolvido por [Hannover22](https://github.com/Hannover22).
