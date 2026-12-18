<div align="center">

# ClyvoVet

**A jornada de saúde do pet em um só lugar: contínua, preventiva e integrada.**

Tutores, clínicas e veterinários conectados por uma plataforma com API, app mobile, banco de dados, nuvem e inteligência artificial.

![.NET](https://img.shields.io/badge/.NET_10-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Java](https://img.shields.io/badge/Spring_Boot-6DB33F?style=for-the-badge&logo=springboot&logoColor=white)
![React Native](https://img.shields.io/badge/React_Native-20232A?style=for-the-badge&logo=react&logoColor=61DAFB)
![TypeScript](https://img.shields.io/badge/TypeScript-3178C6?style=for-the-badge&logo=typescript&logoColor=white)
![Oracle](https://img.shields.io/badge/Oracle-F80000?style=for-the-badge&logo=oracle&logoColor=white)
![Azure](https://img.shields.io/badge/Azure-0078D4?style=for-the-badge&logo=microsoftazure&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-2496ED?style=for-the-badge&logo=docker&logoColor=white)
![Node.js](https://img.shields.io/badge/Node.js-339933?style=for-the-badge&logo=nodedotjs&logoColor=white)

</div>

---

## Sobre o projeto

Hoje o tutor só leva o pet ao veterinário em momentos pontuais: vacinas, emergências, exames. Sem continuidade, surgem vacinas esquecidas, tratamentos abandonados e pouca previsibilidade para as clínicas.

O **ClyvoVet** resolve isso centralizando o histórico de saúde do animal e gerando **alertas preventivos automáticos**. O projeto foi desenvolvido no **Challenge FIAP 2026**, em parceria com a Clyvo Vet.

### Principais funcionalidades

- **Cadastro de tutores, pets, clínicas e veterinários**
- **Agendamento e atendimento de consultas**, com diagnóstico e tratamento registrados pelo veterinário
- **Carteira de vacinação** e controle de medicamentos
- **Alertas automáticos:** vacina vencida, retorno pendente e medicamento acabando
- **Autenticação por perfil** (tutor e veterinário) com JWT
- **Assistente com IA generativa** que transforma o histórico do pet em recomendações claras
- **Deploy em nuvem** com containers na Azure

---

## Estrutura do monorepo

```text
clyvovet/
├── api-dotnet/     # API REST em ASP.NET Core (.NET 10)
├── api-java/       # API REST + app web em Spring Boot
├── mobile/         # App React Native (Expo) para tutor e veterinário
├── database/       # Modelagem relacional e scripts Oracle SQL / PL/SQL
├── devops-cloud/   # Docker e deploy na Azure (ACR, ACI, Key Vault)
├── ai-iot/         # Assistente de cuidado contínuo (regras + IA generativa)
└── qa-tests/       # Release plan, roadmap e estratégia de qualidade
```

| Módulo | O que é | Tecnologias | Docs |
|---|---|---|---|
| [`api-dotnet`](api-dotnet) | API RESTful com Swagger/Scalar, health checks, logs e tracing | .NET 10, EF Core, Oracle, Serilog, OpenTelemetry, xUnit | [README](api-dotnet/README.md) |
| [`api-java`](api-java) | API REST e aplicação web com login por perfil | Spring Boot, Gradle, Thymeleaf, Spring Security, JWT, Oracle | [README](api-java/README.md) |
| [`mobile`](mobile) | App com jornadas separadas para tutor e veterinário | Expo, React Native, TypeScript, TanStack Query, Axios | [README](mobile/README.md) |
| [`database`](database) | Modelo relacional (3FN), carga de dados e PL/SQL | Oracle SQL, procedures, functions, triggers | [README](database/README.md) |
| [`devops-cloud`](devops-cloud) | API containerizada e publicada na nuvem | Docker, Azure Container Registry/Instances, Key Vault | [README](devops-cloud/README.md) |
| [`ai-iot`](ai-iot) | Motor de regras + IA generativa com dashboard | Node.js, OpenAI (opcional) | [README](ai-iot/readme.md) |
| [`qa-tests`](qa-tests) | Plano de releases e roadmap de entregas | Markdown, PDF | [Release plan](qa-tests/clyvovet-release-plan.md) |

---

## Arquitetura

```text
┌────────────────┐   HTTP + JWT   ┌──────────────────────┐   JDBC   ┌──────────────────────┐
│  mobile/       │ ─────────────► │  api-java/           │ ───────► │  Oracle Database     │
│  Expo / RN     │                │  Spring Boot + Web   │          │  (scripts: database/)│
└────────────────┘                └──────────────────────┘          └──────────▲───────────┘
                                                                               │ EF Core
                                  ┌──────────────────────┐                     │
                                  │  api-dotnet/         │ ────────────────────┘
                                  │  ASP.NET Core        │
                                  └──────────────────────┘

┌────────────────────────────┐    ┌──────────────────────────────────────────────────────┐
│  ai-iot/                   │    │  devops-cloud/                                       │
│  regras + IA generativa    │    │  Docker + Azure (ACR, ACI, Key Vault) para a API Java│
│  (Node.js, módulo isolado) │    │  e o Oracle em container                             │
└────────────────────────────┘    └──────────────────────────────────────────────────────┘
```

> `api-java` e `api-dotnet` implementam o mesmo domínio em tecnologias diferentes. O app `mobile` consome a API Spring Boot, e `ai-iot` é um módulo independente com seus próprios dados de exemplo.

---

## Como executar

> Pré-requisitos gerais: Git, acesso a um Oracle Database e, conforme o módulo, JDK, .NET SDK, Node.js e Docker.

<details>
<summary><b>Banco de dados</b></summary>

Execute no Oracle os scripts de `database/Sprint 2/` e `database/Sprint 3/` (`clyvovetch.sql` e `clyvovetch_sprint3.sql`).
</details>

<details>
<summary><b>API Java</b></summary>

```bash
cd api-java
# crie src/main/resources/application-local.properties com:
#   spring.datasource.password=SUA_SENHA_AQUI
export JWT_SECRET=$(openssl rand -base64 32)   # opcional em desenvolvimento
./gradlew bootRun
```
Swagger: `http://localhost:8080/swagger-ui.html`
</details>

<details>
<summary><b>API .NET</b></summary>

```bash
cd api-dotnet/src/ClyvoVet
# ajuste ConnectionStrings:OracleConnection em appsettings.json
dotnet run
```
Testes: `dotnet test ClyvoVet.slnx` a partir de `api-dotnet/src`.
</details>

<details>
<summary><b>App mobile</b></summary>

```bash
cd mobile
npm install
cp .env.example .env     # ajuste EXPO_PUBLIC_API_URL para a URL da API Java
npx expo start
```
</details>

<details>
<summary><b>IA + IoT</b></summary>

```bash
cd ai-iot/src/api
npm install
cp .env.example .env     # OPENAI_API_KEY é opcional (sem ela, roda em modo simulado)
npm start
```
Abra `ai-iot/src/dashboard/index.html` no navegador.
</details>

<details>
<summary><b>Deploy na Azure</b></summary>

Scripts em `devops-cloud/scripts_ssh/`, na ordem: `00_setup.sh` → `01_build-push.sh` → `01b_key-vault.sh` → `02_aci-oracle.sh` → `03_aci-api.sh`. O `99_delete-all.sh` remove os recursos. Detalhes no [README do módulo](devops-cloud/README.md).
</details>

---

## Demonstrações

- [App mobile](https://youtu.be/SlxU2w0kIjw)
- [API e aplicação web (Java)](https://youtu.be/22aJcCVcHc4)

---

## Segurança

Nenhuma credencial real é versionada. Valores sensíveis usam placeholders (`SUA_SENHA_AQUI`) ou variáveis de ambiente (`JWT_SECRET`, `ORACLE_PASSWORD`, `OPENAI_API_KEY`). Arquivos `.env` e `application-local.properties` estão no `.gitignore`.

---

## Equipe

| Nome | RM |
|---|---|
| Gustavo Barrios de Araujo | 563358 |
| Matheus Almeida Ribeiro | 562980 |
| Phietro Solon Oliveira | 563842 |

**Turma 2TDSPW** · Análise e Desenvolvimento de Sistemas · [FIAP](https://www.fiap.com.br)
