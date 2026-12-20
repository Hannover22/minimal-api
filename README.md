# 🚀 Minimal API

Projeto desenvolvido em **C# e .NET** com foco no aprendizado e na implementação de APIs utilizando a abordagem Minimal API do ASP.NET Core.

## 📋 Sobre o projeto

O Minimal API é um projeto voltado ao desenvolvimento de aplicações backend utilizando a estrutura Minimal APIs, recurso do ASP.NET Core que permite criar endpoints HTTP de maneira simplificada, reduzindo a necessidade de estruturas adicionais.

O repositório também possui um projeto separado para testes, permitindo organizar a aplicação e suas verificações em diferentes partes da solução.

## 🛠️ Tecnologias utilizadas

- **C#** – Linguagem de programação.
- **.NET / ASP.NET Core** – Plataforma para desenvolvimento de APIs.
- **Minimal APIs** – Abordagem simplificada para criação de endpoints HTTP.
- **Visual Studio** – Ambiente de desenvolvimento.

## 🏗️ Estrutura do projeto

A solução está organizada em dois projetos principais:

```text
minimal-api/
│
├── Api/
│   └── Implementação da API
│
├── Test/
│   └── Projeto de testes
│
├── minimal-api.sln
└── .gitignore
```

| Projeto | Responsabilidade |
|---|---|
| `Api` | Contém a implementação da API e seus endpoints. |
| `Test` | Projeto destinado à implementação e execução de testes. |

## 📚 Conceitos trabalhados

### Minimal APIs

- Criação de endpoints HTTP.
- Organização de rotas.
- Tratamento de requisições e respostas.
- Desenvolvimento de serviços backend.

### Desenvolvimento de APIs REST

- Comunicação entre cliente e servidor.
- Utilização de métodos HTTP.
- Organização de recursos e endpoints.
- Retorno de respostas HTTP.

### Testes de software

- Separação do projeto de testes.
- Verificação do comportamento da aplicação.
- Organização de testes automatizados.

## 🚀 Como executar

### Pré-requisitos

- Visual Studio ou Visual Studio Code.
- .NET SDK compatível com a solução.

### Instalação

1. Clone o repositório:

   ```bash
   git clone https://github.com/Hannover22/minimal-api.git
   ```

2. Entre na pasta do projeto:

   ```bash
   cd minimal-api
   ```

3. Abra a solução `minimal-api.sln` no Visual Studio.

4. Restaure as dependências:

   ```bash
   dotnet restore
   ```

5. Execute a API:

   ```bash
   dotnet run --project Api
   ```

6. Para executar os testes:

   ```bash
   dotnet test
   ```

## 🎯 Objetivos de aprendizado

- Compreender o funcionamento de APIs utilizando ASP.NET Core.
- Desenvolver endpoints com Minimal APIs.
- Trabalhar com requisições e respostas HTTP.
- Entender os fundamentos de APIs REST.
- Organizar aplicações backend em projetos separados.
- Praticar testes automatizados.
- Aprimorar conhecimentos em C# e .NET.

## 👨‍💻 Autor

Desenvolvido por [Hannover22](https://github.com/Hannover22).

---

*Projeto desenvolvido para fins educacionais e de aprimoramento dos conhecimentos em desenvolvimento backend com C# e .NET.*
