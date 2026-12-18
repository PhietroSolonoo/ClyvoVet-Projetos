# 🐾 Assistente de Cuidado Contínuo do Pet (ClyvoVet + IA)

Entrega 3 — Disruptive Architectures: IoT, IoB & Generative IA.

---

## 📋 Sumário

- [📖 Sobre o projeto](#-sobre-o-projeto)
- [🧠 Abordagem de IA escolhida — motor de regras + IA Generativa (híbrido)](#-abordagem-de-ia-escolhida--motor-de-regras--ia-generativa-híbrido)
- [📊 Dados utilizados pela IA](#-dados-utilizados-pela-ia)
- [🏗️ Arquitetura](#️-arquitetura)
- [🔄 Fluxo de funcionamento](#-fluxo-de-funcionamento)
- [🧪 Endpoints da API](#-endpoints-da-api)
- [🧱 Estrutura do projeto](#-estrutura-do-projeto)
- [⚙️ Pré-requisitos](#️-pré-requisitos)
- [🚀 Como executar](#-como-executar)
- [🛠️ Tecnologias utilizadas](#️-tecnologias-utilizadas)
- [✅ Resultados parciais](#-resultados-parciais)
- [🎬 Roteiro sugerido para o vídeo pitch](#-roteiro-sugerido-para-o-vídeo-pitch-5-min)
- [👥 Equipe](#-equipe)

---

## 📖 Sobre o projeto

Ao longo da jornada de cuidado do pet, dois papéis perdem tempo e contexto:

- **O tutor** não sabe priorizar cuidados: vacina atrasada, tempo sem retorno,
  mudança de comportamento que merece atenção. As informações existem no
  histórico, mas ninguém as transforma em uma recomendação clara.
- **O veterinário** perde tempo reconstruindo o histórico do pet (vacinas,
  consultas, medicamentos, comportamento) antes de cada atendimento.

O **Assistente de Cuidado Contínuo** resolve isso lendo o histórico do pet e
transformando-o em sinais objetivos + uma recomendação em linguagem natural,
tanto para o tutor quanto para a clínica.

---

## 🧠 Abordagem de IA escolhida — motor de regras + IA Generativa (híbrido)

Duas abordagens puras foram descartadas:

- **Só regras determinísticas**: cobre a parte objetiva (datas de vacina,
  tempo sem consulta), mas não conversa com o tutor nem prioriza quando há
  múltiplos sinais ao mesmo tempo.
- **Só LLM/IA Generativa**: seria capaz de gerar texto natural, mas decidir
  "a vacina venceu há X dias" a partir de uma data é um cálculo determinístico
  — deixar isso a cargo de um LLM introduz risco de alucinação em algo que não
  deveria ser probabilístico.

Por isso a solução combina os dois, dividindo responsabilidade por
capacidade real de cada técnica:

1. **Motor de regras** ([`rules.js`](src/api/rules.js)) lê os dados
   estruturados do pet e calcula **sinais objetivos e auditáveis**: vacina
   vencida/próxima do vencimento, tempo desde a última consulta, palavras-chave
   de alerta em observações de comportamento.
2. **IA Generativa (LLM)** ([`ai.js`](src/api/ai.js)) recebe os sinais do
   motor de regras + o histórico do pet e **prioriza e traduz isso em
   linguagem natural**: qual é o próximo passo mais importante, uma
   recomendação de serviço, ou a resposta a uma pergunta livre do tutor
   (assistente conversacional).

Se a variável `OPENAI_API_KEY` não estiver configurada, `ai.js` cai
automaticamente para um modo simulado (`recomendacaoSimulada` /
`respostaSimulada`), que aplica a mesma lógica de priorização por template —
isso permite rodar e demonstrar o projeto sem exigir uma chave paga,
conforme aceito pelo enunciado ("demonstração funcional real ou simulada").

> **Nota:** o modo simulado responde perguntas sobre **vacina** e
> **consulta** usando os mesmos sinais do motor de regras (dados reais do
> pet). Perguntas fora desses dois temas recebem um aviso informando que
> não há resposta automática — é nesse ponto que a chamada real à OpenAI
> (`chamarLLM`) entraria em produção.

---

## 📊 Dados utilizados pela IA

| Dado | Origem | Uso |
|---|---|---|
| Perfil do pet (espécie, raça, idade, peso) | Cadastro do tutor/clínica | Contextualiza a recomendação (ex: filhote vs. idoso) |
| Histórico de vacinas + próxima dose | Registro da clínica | Motor de regras calcula `vacina_vencida` / `vacina_proxima` |
| Histórico de consultas | Registro da clínica | Motor de regras calcula `consulta_atrasada` |
| Medicamentos em uso | Prescrição do veterinário | Contexto para o LLM (evitar sugerir algo conflitante) |
| Observações de comportamento | Relato do tutor no app | Motor de regras detecta palavras-chave de alerta (`comportamento_alerta`) |

No protótipo, esses dados vêm de [`pets.json`](src/api/pets.json) (arquivo
estático, papel de "banco de dados" simulado). Em produção, viriam do banco
relacional da aplicação ClyvoVet (tabelas de pet, vacina, consulta,
medicamento e observação).

---

## 🏗️ Arquitetura

```text
┌──────────────┐        ┌──────────────────┐        ┌────────────────────────┐
│  Tutor/App   │  HTTP  │   API (Express)  │  lê    │  Banco de dados        │
│  (dashboard) │ ─────► │   server.js      │ ─────► │  (pets.json no MVP)    │
└──────────────┘        └────────┬─────────┘        └────────────────────────┘
                                  │
                                  ▼
                        ┌──────────────────┐
                        │ Motor de regras  │  → sinais objetivos
                        │   rules.js       │    (vacina, consulta, comportamento)
                        └────────┬─────────┘
                                  │ sinais + contexto do pet
                                  ▼
                        ┌──────────────────┐
                        │  IA Generativa   │  → texto priorizado/personalizado
                        │     ai.js        │    (LLM real ou fallback simulado)
                        └────────┬─────────┘
                                  │
                                  ▼
                        ┌──────────────────┐
                        │  Dashboard web   │  exibe sinais + recomendação
                        │  (tutor/clínica) │  + chat do assistente
                        └──────────────────┘
```

---

## 🔄 Fluxo de funcionamento

1. O tutor abre o dashboard e seleciona o pet.
2. O dashboard chama `GET /pets/:id/cuidados`.
3. O motor de regras calcula os sinais a partir dos dados do pet.
4. O componente de IA recebe os sinais + contexto e gera uma recomendação em
   linguagem natural, priorizando o sinal mais urgente.
5. O dashboard exibe os sinais e a recomendação.
6. O tutor pode digitar uma pergunta livre ("Rex pode tomar banho essa
   semana?"), que vai para `POST /assistente/perguntar` e recebe uma resposta
   contextualizada ao histórico daquele pet.

---

## 🧪 Endpoints da API

### ✅ Listar pets

```http
GET /pets
```

### ✅ Buscar pet por id

```http
GET /pets/:id
```

### ✅ Sinais + recomendação de cuidado (núcleo da IA)

```http
GET /pets/:id/cuidados
```

Resposta:

```json
{
  "petId":"pet-001",
  "sinais":[
    {"tipo":"vacina_vencida","nivel":"alto","detalhe":"Antirrábica venceu em 2026-07-10"},
    {"tipo":"consulta_atrasada","nivel":"medio","detalhe":"Última consulta há 296 dias (Coceira excessiva)"}
  ],
  "recomendacao":"Rex: Antirrábica venceu em 2026-07-10. Recomendamos agendar a vacinação o quanto antes."
}
```

### ✅ Assistente conversacional

```http
POST /assistente/perguntar
Content-Type: application/json

{ "petId":"pet-002", "pergunta":"Mia precisa ir ao veterinário essa semana?" }
```

---

## 🧱 Estrutura do projeto

```text
src/
│
├── api/
│   ├── server.js       (rotas HTTP)
│   ├── rules.js        (motor de regras — sinais objetivos)
│   ├── ai.js            (IA generativa — recomendação e assistente, com fallback simulado)
│   ├── pets.json        (dados simulados do "banco")
│   ├── package.json
│   └── .env.example
│
└── dashboard/
    ├── index.html
    ├── style.css
    └── script.js
```

---

## ⚙️ Pré-requisitos

Antes de executar o projeto, certifique-se de ter instalado:

- **Node.js** (LTS mais recente)
- **npm** (instalado junto com o Node.js)
- Um navegador para abrir o dashboard
- *(Opcional)* uma chave da **OpenAI API** — sem ela, o projeto roda em modo simulado

---

## 🚀 Como executar

### 1. Instalar e rodar a API

```bash
git clone https://github.com/Gustavo-B-Araujo/clyvovet-iot.git
cd clyvovet-iot.git
cp .env.example .env
npm install
npm start
```

A API sobe em `http://localhost:3000`. Sem `OPENAI_API_KEY` preenchida no
`.env`, ela já funciona em modo simulado.

### 2. Abrir o dashboard

Abrir `src/dashboard/index.html` diretamente no navegador (ele consome a API
em `http://localhost:3000`).

### 3. Testar os três cenários de exemplo

| Pet | Situação | Recomendação esperada |
|---|---|---|
| **Rex** (`pet-001`) | Vacina vencida + consulta atrasada | Alta urgência |
| **Mia** (`pet-002`) | Comportamento de alerta relatado pelo tutor | Agendar avaliação |
| **Thor** (`pet-003`) | Filhote com tudo em dia, vacina próxima do vencimento | Atenção moderada |

---

## 🛠️ Tecnologias utilizadas

- **Node.js / Express** (API)
- **HTML, CSS, JavaScript** (dashboard)
- **OpenAI API** (IA Generativa), com fallback determinístico simulado
- `pets.json` como banco de dados simulado do MVP

---

## ✅ Resultados parciais

- Motor de regras cobrindo vacina, consulta e comportamento.
- Geração de recomendação personalizada (real via LLM ou simulada) para os
  três pets de exemplo.
- Assistente conversacional respondendo com base no histórico do pet.
- Dashboard funcional consumindo os dois endpoints de IA.

---

## 🎬 Roteiro sugerido para o vídeo pitch (~5 min)

1. **(30s)** Problema: tutor sem priorização, veterinário sem contexto rápido.
2. **(1min)** Solução: motor de regras + IA generativa, por que híbrido (não só
   um dos dois).
3. **(1min)** Dados usados e de onde viriam em produção (tabelas do ClyvoVet).
4. **(1min)** Diagrama de arquitetura (a imagem acima).
5. **(1min)** Demonstração ao vivo: abrir o dashboard, trocar entre Rex/Mia/Thor,
   mostrar os sinais e a recomendação, fazer uma pergunta ao assistente.
6. **(30s)** Benefício para tutor (clareza, menos ansiedade) e para a clínica
   (menos tempo de preparo, mais adesão a vacina/retorno).

# 👥 Equipe

| Nome | RM |
|---|---|
| Phietro Solon Oliveira | RM563842 |
| Matheus Almeida Ribeiro | RM562980 |
| Gustavo Barrios de Araujo | RM563358 |
