# e-Agenda

Sistema de agenda pessoal desenvolvido durante o curso Fullstack da [Academia do Programador](https://www.academiadoprogramador.net) 2026.

Aplicação ASP.NET Core MVC construída em **Clean Architecture**, com gerenciamento de contatos, compromissos, categorias, despesas e tarefas, cobertura de testes automatizados em três níveis (unidade, integração e E2E) e pipeline de CI/CD via GitHub Actions.

## Sumário

- [Arquitetura](#arquitetura)
- [Stack técnica](#stack-técnica)
- [Funcionalidades](#funcionalidades)
- [Como executar o projeto](#como-executar-o-projeto)
- [Testes automatizados](#testes-automatizados)
- [Configurando o Playwright (testes E2E)](#configurando-o-playwright-testes-e2e)
- [Estrutura do repositório](#estrutura-do-repositório)

---

## Arquitetura

O projeto segue os princípios de **Clean Architecture**, organizado em quatro camadas com dependências apontando sempre para o centro:

```
eAgenda.Dominio      → entidades, regras de negócio e contratos de repositório (sem dependências externas)
eAgenda.Aplicacao    → serviços de aplicação (casos de uso), DTOs e orquestração das regras de domínio
eAgenda.Infra        → persistência (EF Core + SQL Server), logging (Serilog + NewRelic)
eAgenda.WebApp       → apresentação (ASP.NET Core MVC), controllers, views e injeção de dependência
```

Cada módulo de negócio (Contato, Compromisso, Categoria, Despesa, Tarefa) atravessa todas as camadas de forma consistente.

## Stack técnica

| Camada          | Tecnologias |
|-----------------|-------------|
| Runtime         | .NET 10.0 |
| Apresentação    | ASP.NET Core MVC, AutoMapper |
| Persistência    | Entity Framework Core 10 (SQL Server), Dapper |
| Domínio/Aplicação | FluentResults (padrão Result para tratamento de erros sem exceções) |
| Observabilidade | Serilog (console, arquivo e NewRelic Logs) |
| Testes de Unidade | MSTest 4.0.2, Moq |
| Testes de Integração | MSTest 4.0.2, EF Core InMemory, NBuilder |
| Testes E2E | MSTest 4.0.2, Microsoft.Playwright.MSTest, `WebApplicationFactory` |
| CI/CD | GitHub Actions (deploy automático) |

## Funcionalidades

### 1. Módulo de Contatos

**Requisitos Funcionais**

- Inserir, editar, excluir e visualizar contatos

**Regras de Negócio**

Campos obrigatórios:

- Nome (2–100 caracteres)
- Email (formato válido)
- Telefone (formato validado: `(XX) XXXX-XXXX` ou `(XX) XXXXX-XXXX`)
- Cargo (opcional)
- Empresa (opcional)

- Não pode haver contatos com o mesmo email e/ou telefone
- Não é permitido excluir um contato que tenha compromissos vinculados

### 2. Módulo de Compromissos

**Requisitos Funcionais**

- Inserir, editar, excluir e visualizar compromissos

**Regras de Negócio**

Campos obrigatórios:

- Assunto (2–100 caracteres)
- Data de Ocorrência
- Hora de Início
- Hora de Término
- Tipo de Compromisso (Remoto ou Presencial)
- Local (obrigatório se presencial)
- Link (obrigatório se remoto)
- Contato (opcional)

- Não pode haver conflito de horários entre compromissos (nem sobreposição parcial)

### 3. Módulo de Categorias

**Requisitos Funcionais**

- Cadastrar, editar, excluir e visualizar categorias
- Visualizar todas as despesas pertencentes a uma categoria específica

**Regras de Negócio**

Campos obrigatórios:

- Título (2–100 caracteres)
- Despesas (vinculadas posteriormente)

- Não pode haver categorias com o mesmo título
- Não é permitido excluir categorias vinculadas a despesas

### 4. Módulo de Despesas

**Requisitos Funcionais**

- Cadastrar, editar, excluir e visualizar despesas

**Regras de Negócio**

Campos obrigatórios:

- Descrição (2–100 caracteres)
- Data de Ocorrência (opcional; data de cadastro por padrão)
- Valor (R$, maior que zero)
- Forma de Pagamento (À Vista, Crédito ou Débito)
- Categorias (uma ou mais)

### 5. Módulo de Tarefas

**Requisitos Funcionais**

- Cadastrar, editar, excluir e visualizar tarefas
- Visualizar todas as tarefas, apenas as pendentes ou apenas as concluídas
- Visualizar tarefas agrupadas por prioridade

**Regras de Negócio**

Campos obrigatórios:

- Título (2–100 caracteres)
- Prioridade (Baixa, Normal, Alta)
- Data de Criação
- Data de Conclusão
- Status de Conclusão
- Percentual Concluído (calculado)
- Itens da Tarefa (opcionais)

#### 5.1 Itens de Tarefa

**Requisitos Funcionais**

- Adicionar, editar e remover itens em uma tarefa
- Concluir/reabrir itens, recalculando automaticamente o percentual de conclusão da tarefa

**Regras de Negócio**

Campos obrigatórios:

- Título (2–100 caracteres)
- Status de Conclusão
- Vínculo obrigatório com uma tarefa

---

## Como executar o projeto

### Pré-requisitos

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB, Docker ou instância própria) — apenas para rodar a aplicação; **os testes não precisam de banco real**
- [Node.js](https://nodejs.org) (opcional, apenas se for reinstalar os browsers do Playwright manualmente)

### Passo a passo

1. Clone o repositório:

   ```bash
   git clone <url-do-seu-repositorio>
   cd e-agenda-web-2026-10
   ```

2. Restaure as dependências:

   ```bash
   dotnet restore
   ```

3. Configure a connection string (arquivo `src/eAgenda.WebApp/appsettings.Development.json`, já incluído com um valor padrão para LocalDB):

   ```json
   {
     "ConnectionStrings": {
       "SqlServerEF": "Server=(localdb)\\MSSQLLocalDB;Database=eAgendaOrm;TrustServerCertificate=True;Trusted_Connection=True;MultipleActiveResultSets=True"
     }
   }
   ```

   Ajuste para sua instância de SQL Server, se necessário.

4. Aplique as migrações (a aplicação também migra automaticamente em ambiente de Desenvolvimento ao iniciar, mas você pode rodar manualmente):

   ```bash
   dotnet ef database update --project src/eAgenda.Infra --startup-project src/eAgenda.WebApp
   ```

5. Execute o projeto:

   ```bash
   dotnet run --project src/eAgenda.WebApp
   ```

6. Acesse `https://localhost:<porta>` (a porta é exibida no terminal ao iniciar).

---

## Testes automatizados

O projeto conta com **três níveis de testes**, organizados em projetos separados dentro de `tests/`, todos usando **MSTest 4.0.2**:

| Projeto | O que testa | Ferramentas | Precisa de banco/browser? |
|---|---|---|---|
| `eAgenda.Testes.Unidade` | Regras de domínio (entidades) e casos de uso (serviços de aplicação), com repositórios mockados | Moq | Não |
| `eAgenda.Testes.Integracao` | Repositórios EF Core reais (queries, includes, persistência) | EF Core InMemory, NBuilder | Não (usa banco em memória) |
| `eAgenda.Testes.E2E` | Jornadas completas do usuário na aplicação real, via navegador | Playwright, `WebApplicationFactory` | Sim, mas tudo automatizado (sobe a app + banco InMemory + browser headless) |

### Rodando todos os testes

```bash
dotnet test
```

### Rodando um projeto específico

```bash
dotnet test tests/eAgenda.Testes.Unidade
dotnet test tests/eAgenda.Testes.Integracao
dotnet test tests/eAgenda.Testes.E2E
```

### Cobertura por módulo

Cada módulo de negócio tem testes de domínio e de casos de uso na camada de Unidade, testes de repositório na camada de Integração, e jornadas de usuário (com Page Objects) na camada E2E:

- **Contato** — cadastro, edição, exclusão (com e sem compromissos vinculados), validações de email/telefone/nome
- **Compromisso** — cadastro presencial/remoto, conflito de horários, edição, exclusão
- **Categoria** — cadastro, título duplicado, exclusão (com e sem despesas vinculadas), detalhes com despesas
- **Despesa** — cadastro com uma ou mais categorias, validação de valor, exclusão
- **Tarefa / Item de Tarefa** — cadastro, conclusão/reabertura, filtros (pendentes/concluídas), agrupamento por prioridade, adição/edição/remoção de itens com recálculo de percentual

---

## Configurando o Playwright (testes E2E)

Os testes E2E usam o Playwright para automatizar um navegador real (Chromium, headless por padrão). Depois do primeiro build do projeto de testes E2E, é necessário instalar os browsers do Playwright **uma vez**.

### 1. Faça o build do projeto de E2E (gera o script de instalação)

```bash
dotnet build tests/eAgenda.Testes.E2E
```

Isso gera o arquivo `playwright.ps1` dentro de `tests/eAgenda.Testes.E2E/bin/Debug/net10.0/`.

### 2. Instale os browsers

**Windows (PowerShell 7 / `pwsh`):**

```powershell
pwsh -File tests/eAgenda.Testes.E2E/bin/Debug/net10.0/playwright.ps1 install
```

> Se não tiver o PowerShell 7 instalado: `winget install --id Microsoft.PowerShell -e`

**Linux / macOS:**

```bash
pwsh tests/eAgenda.Testes.E2E/bin/Debug/net10.0/playwright.ps1 install
```

> Se não tiver o `pwsh`: siga as instruções em [learn.microsoft.com/powershell](https://learn.microsoft.com/powershell/scripting/install/installing-powershell)

**Alternativa via `dotnet tool` (qualquer SO, sem depender do PowerShell):**

```bash
dotnet tool install --global Microsoft.Playwright.CLI
playwright install
```

### 3. Rode os testes E2E

```bash
dotnet test tests/eAgenda.Testes.E2E
```

### Como funciona por baixo dos panos

- `TestApplicationFactory` sobe a aplicação real em uma porta Kestrel aleatória, trocando o banco de dados por um EF Core InMemory isolado por teste.
- O ambiente é forçado para `Testing` via variável de ambiente (`ASPNETCORE_ENVIRONMENT`), o que desativa a integração com o NewRelic (`appsettings.Testing.json`).
- Cada classe de teste usa **Page Objects** (ex.: `ContatoListarPage`, `ContatoFormPage`) para encapsular a interação com a UI, mantendo os testes legíveis e de fácil manutenção.
- Os testes rodam em paralelo (`MSTestSettings.cs`, 4 workers) para reduzir o tempo total de execução.

### Rodando com interface visível (debug)

Por padrão os testes rodam headless. Para ver o navegador durante a execução, edite `tests/eAgenda.Testes.E2E/playwright.runsettings`:

```xml
<LaunchOptions>
  <Headless>false</Headless>
</LaunchOptions>
```

e rode com:

```bash
dotnet test tests/eAgenda.Testes.E2E --settings tests/eAgenda.Testes.E2E/playwright.runsettings
```

---

## Estrutura do repositório

```
e-agenda-web-2026-10/
├── src/
│   ├── eAgenda.Dominio/         # Entidades e regras de negócio
│   ├── eAgenda.Aplicacao/       # Serviços de aplicação (casos de uso) e DTOs
│   ├── eAgenda.Infra/           # EF Core, repositórios, logging
│   └── eAgenda.WebApp/          # Controllers, Views, Program.cs
├── tests/
│   ├── eAgenda.Testes.Unidade/     # Testes de domínio e casos de uso (Moq)
│   ├── eAgenda.Testes.Integracao/  # Testes de repositório (EF Core InMemory)
│   └── eAgenda.Testes.E2E/         # Testes de jornada do usuário (Playwright)
├── .github/workflows/           # Pipeline de CI/CD
└── eAgenda.slnx                 # Solução
```

---

## Requisitos

- .NET 10.0 SDK
- SQL Server (para rodar a aplicação — não necessário para os testes)
- PowerShell 7 (`pwsh`), apenas para instalar os browsers do Playwright
