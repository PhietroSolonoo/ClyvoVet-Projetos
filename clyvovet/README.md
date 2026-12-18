# 🐾 ClyvoVet

Plataforma para centralizar a **jornada de saúde do pet** — tutores, clínicas e veterinários em um só lugar — transformando o cuidado veterinário de episódico e reativo em **contínuo, preventivo e integrado** (vacinas, consultas, medicamentos, exames e alertas automáticos).

Projeto desenvolvido no **Challenge FIAP 2026** em parceria com a Clyvo Vet.

---

## 🧱 Estrutura do monorepo

```text
clyvovet/
├── api-dotnet/     # API REST em ASP.NET Core (.NET 10) + EF Core + Oracle
├── api-java/       # API REST + app web em Spring Boot (Thymeleaf, Spring Security, JWT) + Oracle
├── mobile/         # App React Native (Expo + TypeScript) para tutor e veterinário
├── database/       # Modelagem relacional e scripts Oracle SQL / PL/SQL
├── devops-cloud/   # Dockerfile, scripts Azure (ACR, ACI, Key Vault) e documentação de deploy
├── ai-iot/         # Assistente de cuidado contínuo: motor de regras + IA generativa (Node.js)
├── qa-tests/       # Release plan, roadmap de entregas e estratégia de qualidade
├── README.md
└── .gitignore
```

| Módulo | Stack principal | Documentação |
|---|---|---|
| `api-dotnet` | .NET 10, EF Core, Oracle, Serilog, OpenTelemetry, xUnit | [api-dotnet/README.md](api-dotnet/README.md) |
| `api-java` | Java, Spring Boot, Gradle, Thymeleaf, Spring Security, JJWT, Oracle | [api-java/README.md](api-java/README.md) |
| `mobile` | Expo, React Native, TypeScript, TanStack Query, Axios | [mobile/README.md](mobile/README.md) |
| `database` | Oracle SQL, PL/SQL (procedures, functions, triggers) | [database/README.md](database/README.md) |
| `devops-cloud` | Docker, Azure Container Registry / Instances, Azure Key Vault | [devops-cloud/README.md](devops-cloud/README.md) |
| `ai-iot` | Node.js, motor de regras, OpenAI (opcional), dashboard web | [ai-iot/readme.md](ai-iot/readme.md) |
| `qa-tests` | Release plan e roadmap (Markdown/PDF) | [qa-tests/clyvovet-release-plan.md](qa-tests/clyvovet-release-plan.md) |

---

## 🏗️ Visão geral da arquitetura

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

> As APIs `api-java` e `api-dotnet` implementam o mesmo domínio em tecnologias diferentes (disciplinas distintas do curso). O app `mobile` consome a API Spring Boot, e `ai-iot` é um módulo independente com seus próprios dados de exemplo.

---

## ▶️ Como rodar cada módulo

Cada módulo tem seu próprio README com detalhes. Resumo rápido:

### Banco de dados (`database/`)
Execute no Oracle os scripts em `database/Sprint 2/` e `database/Sprint 3/` (`clyvovetch.sql`, `clyvovetch_sprint3.sql`).

### API Java (`api-java/`)
```bash
cd api-java
# crie src/main/resources/application-local.properties com:
#   spring.datasource.password=SUA_SENHA_AQUI
export JWT_SECRET=$(openssl rand -base64 32)   # opcional em dev
./gradlew bootRun
```
Swagger em `http://localhost:8080/swagger-ui.html`.

### API .NET (`api-dotnet/`)
```bash
cd api-dotnet/src/ClyvoVet
# ajuste ConnectionStrings:OracleConnection em appsettings.json (User Id / Password / Data Source)
dotnet run
```
Testes: `dotnet test ClyvoVet.slnx` a partir de `api-dotnet/src`.

### Mobile (`mobile/`)
```bash
cd mobile
npm install
cp .env.example .env     # ajuste EXPO_PUBLIC_API_URL para a URL da API Java
npx expo start
```

### IA + IoT (`ai-iot/`)
```bash
cd ai-iot/src/api
npm install
cp .env.example .env     # OPENAI_API_KEY é opcional (sem ela, roda em modo simulado)
npm start
```
Abra `ai-iot/src/dashboard/index.html` no navegador para o dashboard.

### DevOps / Cloud (`devops-cloud/`)
Scripts de deploy em `devops-cloud/scripts_ssh/` (ordem: `00_setup.sh` → `01_build-push.sh` → `01b_key-vault.sh` → `02_aci-oracle.sh` → `03_aci-api.sh`; `99_delete-all.sh` remove os recursos). Veja o [README do módulo](devops-cloud/README.md).

---

## 🔐 Segurança e configuração

Nenhuma senha ou chave real é versionada. Valores sensíveis usam placeholders (`SUA_SENHA_AQUI`) ou variáveis de ambiente (`JWT_SECRET`, `ORACLE_PASSWORD`, `OPENAI_API_KEY`). Arquivos `.env` e `application-local.properties` estão no `.gitignore`.

---

## 👥 Equipe

| Nome | RM |
|---|---|
| Gustavo Barrios de Araujo | 563358 |
| Matheus Almeida Ribeiro | 562980 |
| Phietro Solon Oliveira | 563842 |

Turma 2TDSPW — Análise e Desenvolvimento de Sistemas — FIAP.
