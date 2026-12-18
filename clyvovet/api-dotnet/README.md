# CLYVO VET API

## Descrição do Projeto

A **CLYVO VET API** é uma API RESTful desenvolvida em ASP.NET Core para gerenciamento inteligente da jornada de saúde animal.

O projeto permite o controle de:

* Tutores
* Pets
* Clínicas veterinárias
* Consultas
* Vacinas
* Medicamentos
* Alertas automáticos

A aplicação utiliza:

* ASP.NET Core Web API
* Entity Framework Core
* Oracle Database
* OpenAPI/Swagger
* Scalar API Reference
* Health Checks, logging estruturado (Serilog) e tracing/métricas (OpenTelemetry)
* Testes automatizados unitários e de integração (xUnit)

O objetivo da plataforma é transformar o cuidado veterinário em um modelo contínuo, preventivo e integrado.

---

# Tecnologias Utilizadas

* .NET 10
* ASP.NET Core
* Entity Framework Core
* Oracle Entity Framework Core
* OpenAPI
* Scalar.AspNetCore
* Serilog (console + arquivo)
* OpenTelemetry (tracing e métricas)
* Microsoft.Extensions.Diagnostics.HealthChecks
* xUnit, Moq e Microsoft.AspNetCore.Mvc.Testing (testes)

---

# Estrutura do Projeto

```bash
Advanced Business Development with .NET/
 ├── src/
 │   ├── ClyvoVet.slnx
 │   └── ClyvoVet/
 │       ├── Controllers/
 │       ├── Data/
 │       │   └── Migrations/
 │       ├── DTOs/
 │       ├── HealthChecks/
 │       ├── Logging/
 │       ├── Models/
 │       ├── Services/
 │       ├── Program.cs
 │       ├── appsettings.json
 │       └── ClyvoVet.csproj
 └── tests/
     ├── ClyvoVet.UnitTests/
     │   ├── Domain/          # RiscoServiceTests (lógica pura)
     │   ├── Application/     # AlertaServiceTests (EF Core InMemory + Moq)
     │   └── Fixtures/
     └── ClyvoVet.IntegrationTests/
         ├── Controllers/
         └── Fixtures/         # CustomWebApplicationFactory + Collection Fixture
```

---

# Configuração do Banco Oracle

Configure a connection string no arquivo `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "OracleConnection": "User Id=USUARIO;Password=SENHA;Data Source=HOST:PORTA/SERVICE_NAME"
  }
}
```

Exemplo:

```json
{
  "ConnectionStrings": {
    "OracleConnection": "User Id=system;Password=123456;Data Source=localhost:1521/XEPDB1"
  }
}
```

---

# Instalação e Execução

## 1. Clonar o repositório

```bash
git clone https://github.com/Gustavo-B-Araujo/ch-clyvo-vet.git
```

---

## 2. Acessar a pasta do projeto

```bash
cd "ch-clyvo-vet/Advanced Business Development with .NET/src/ClyvoVet"
```

---

## 3. Restaurar dependências

```bash
dotnet restore
```

---

## 4. Executar a aplicação

```bash
dotnet run
```

A API será iniciada em:

```bash
https://localhost:7191/scalar/v1
```

---

# Documentação da API

## OpenAPI JSON

```bash
/openapi/v1.json
```

## Scalar API Reference

```bash
/scalar/v1
```

---

# Monitoramento e Observabilidade

## Health Checks

A API expõe três endpoints de verificação de saúde, todos retornando um JSON com o status geral, a duração de cada
verificação e o detalhamento por check:

| Endpoint       | O que verifica                                                          |
| -------------- | ------------------------------------------------------------------------ |
| `/health`      | Todos os checks registrados (liveness + conectividade com o Oracle)      |
| `/health/live` | Apenas o liveness check (`self`) — confirma que o processo da API está no ar |
| `/health/ready`| Apenas o check de prontidão (`oracle-database`) — confirma a conexão com o banco |

Exemplo de resposta de `/health`:

```json
{
  "status": "Healthy",
  "totalDuration": 12.34,
  "checks": [
    { "name": "self", "status": "Healthy", "description": "API em execução.", "durationMs": 0.01, "tags": ["live"] },
    { "name": "oracle-database", "status": "Healthy", "description": "Conexão com o Oracle Database está saudável.", "durationMs": 8.2, "tags": ["ready", "db"] }
  ]
}
```

Para monitorar a aplicação em produção, faça polling periódico em `/health/live` (o processo respondeu?) e
`/health/ready` (o banco está acessível?) — é o padrão liveness/readiness usado por orquestradores como Kubernetes e
pelo Azure Container Apps/App Service health check.

## Logging estruturado

Os logs são emitidos via **Serilog**, em dois destinos simultâneos:

* **Console**, no formato `[HH:mm:ss NÍVEL] TraceId=<trace> mensagem`;
* **Arquivo**, em `logs/clyvovet-AAAAMMDD.log` (rotação diária, mantendo os últimos 14 arquivos).

Cada linha de log é correlacionada com o `TraceId` do OpenTelemetry da requisição atual (via `TraceIdEnricher`), o que
permite cruzar uma linha de log com o trace distribuído correspondente. As requisições HTTP em si (rota, status code,
tempo de resposta) são logadas automaticamente pelo middleware `UseSerilogRequestLogging()`.

## Tracing e métricas (OpenTelemetry)

A aplicação usa **OpenTelemetry** para tracing distribuído e métricas de desempenho, instrumentando automaticamente:

* ASP.NET Core (cada requisição vira um *span*, com status HTTP e tempo de resposta);
* `HttpClient` (chamadas HTTP de saída, se houver);
* Entity Framework Core (cada comando executado no Oracle vira um *span* filho da requisição).

Em desenvolvimento, os spans e métricas (tempo de resposta, contagem de requisições por status) são exportados para o
**console** (`ConsoleExporter`) — acompanhe a saída do `dotnet run` para ver cada trace e cada coleta de métrica.

---

# Rotas da API

## Tutores

| Método | Rota                     | Descrição              |
| ------ | ------------------------ | ---------------------- |
| GET    | `/api/tutores`           | Lista todos os tutores |
| GET    | `/api/tutores/{id}`      | Busca tutor por ID     |
| GET    | `/api/tutores/{id}/pets` | Lista pets do tutor    |
| POST   | `/api/tutores`           | Cria um tutor          |
| PUT    | `/api/tutores/{id}`      | Atualiza um tutor      |
| DELETE | `/api/tutores/{id}`      | Remove um tutor        |

---

## Pets

| Método | Rota             | Descrição           |
| ------ | ---------------- | ------------------- |
| GET    | `/api/pets`      | Lista todos os pets |
| GET    | `/api/pets/{id}` | Busca pet por ID    |
| POST   | `/api/pets`      | Cria um pet         |
| PUT    | `/api/pets/{id}` | Atualiza um pet     |
| DELETE | `/api/pets/{id}` | Remove um pet       |

---

## Clínicas

| Método | Rota                 | Descrição            |
| ------ | -------------------- | -------------------- |
| GET    | `/api/clinicas`      | Lista clínicas       |
| GET    | `/api/clinicas/{id}` | Busca clínica por ID |
| POST   | `/api/clinicas`      | Cria clínica         |
| PUT    | `/api/clinicas/{id}` | Atualiza clínica     |
| DELETE | `/api/clinicas/{id}` | Remove clínica       |

---

## Consultas

| Método | Rota                  | Descrição             |
| ------ | --------------------- | --------------------- |
| GET    | `/api/consultas`      | Lista consultas       |
| GET    | `/api/consultas/{id}` | Busca consulta por ID |
| POST   | `/api/consultas`      | Cria consulta         |
| PUT    | `/api/consultas/{id}` | Atualiza consulta     |
| DELETE | `/api/consultas/{id}` | Remove consulta       |

---

## Vacinas

| Método | Rota                | Descrição           |
| ------ | ------------------- | ------------------- |
| GET    | `/api/vacinas`      | Lista vacinas       |
| GET    | `/api/vacinas/{id}` | Busca vacina por ID |
| POST   | `/api/vacinas`      | Cria vacina         |
| PUT    | `/api/vacinas/{id}` | Atualiza vacina     |
| DELETE | `/api/vacinas/{id}` | Remove vacina       |

---

## Medicamentos

| Método | Rota                     | Descrição                |
| ------ | ------------------------ | ------------------------ |
| GET    | `/api/medicamentos`      | Lista medicamentos       |
| GET    | `/api/medicamentos/{id}` | Busca medicamento por ID |
| POST   | `/api/medicamentos`      | Cria medicamento         |
| PUT    | `/api/medicamentos/{id}` | Atualiza medicamento     |
| DELETE | `/api/medicamentos/{id}` | Remove medicamento       |

---

## Alertas

| Método | Rota                            | Descrição              |
| ------ | ------------------------------- | ---------------------- |
| GET    | `/api/alertas`                  | Lista alertas          |
| GET    | `/api/alertas/{id}`             | Busca alerta por ID    |
| POST   | `/api/alertas/gerar-global`     | Gera alertas globais   |
| PATCH  | `/api/alertas/{id}/marcar-lido` | Marca alerta como lido |
| DELETE | `/api/alertas/{id}`             | Remove alerta          |

---

# Testes Automatizados

O projeto tem dois projetos de teste em `tests/`, seguindo o padrão **AAA** (Arrange, Act, Assert) e a convenção de
nomes `MetodoTestado_Cenario_ResultadoEsperado`:

* **`ClyvoVet.UnitTests`** — testa `RiscoService` (lógica pura de cálculo de risco) e `AlertaService` (camada de
  aplicação), usando **xUnit** + **Moq** (mock de `IClock` para controlar a data "hoje" nos testes) + EF Core InMemory.
* **`ClyvoVet.IntegrationTests`** — testa os endpoints reais dos controllers via `WebApplicationFactory`, com uma
  `CustomWebApplicationFactory` que troca o Oracle por um banco EF Core InMemory. Uma **Collection Fixture**
  (`[Collection("Integration Tests")]`) compartilha uma única instância da API entre todas as classes de teste,
  evitando subir o host uma vez por classe.

## Como rodar os testes

Da raiz do projeto (`src/ClyvoVet.slnx` referencia os dois projetos de teste):

```bash
cd "Advanced Business Development with .NET/src"
dotnet test ClyvoVet.slnx
```

Ou rodando cada projeto isoladamente:

```bash
dotnet test ../tests/ClyvoVet.UnitTests
dotnet test ../tests/ClyvoVet.IntegrationTests
```

---

# Funcionalidades do Sistema

* Cadastro de tutores e pets
* Gerenciamento de vacinas
* Controle de consultas veterinárias
* Controle de medicamentos
* Sistema automático de alertas
* Avaliação de risco dos pets
* Integração com Oracle Database
* Documentação automática da API
* Health Checks de liveness/readiness (`/health`, `/health/live`, `/health/ready`)
* Logging estruturado correlacionado por TraceId (Serilog)
* Tracing distribuído e métricas de desempenho (OpenTelemetry)
* Suíte de testes automatizados (unitários e de integração)

---

# Autor

Projeto desenvolvido para o desafio técnico da plataforma CLYVO VET.
