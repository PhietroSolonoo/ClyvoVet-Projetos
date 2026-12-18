<div align="center">

# 🐾 CLYVO VET

## Release Plan e Roadmap de Entregas

**Challenge FIAP 2026 — Jornada Contínua do Responsável pelo Pet**

**Grupo: ClyvoVet**

| Integrante | RM |
|---|---|
| Gustavo Barrios de Araújo | RM563358 |
| Matheus Almeida Ribeiro | RM562980 |
| Phietro Solon Oliveira | RM563842 |

Azure DevOps: [dev.azure.com/RM563358/Clyvo-vet](https://dev.azure.com/RM563358/Clyvo-vet/_workitems/recentlyupdated/)

</div>

---

# CLYVO VET — Release Plan e Roadmap de Entregas

**Challenge FIAP 2026 — Jornada Contínua do Responsável pelo Pet**
Squad: 3 integrantes · 04/08/2026 a 12/09/2026 · 4 Sprints · Scrum
Estimativa: **Story Points (Fibonacci: 1, 2, 3, 5, 8, 13)** no campo *Effort* do PBI e **Remaining Work** em horas nas Tasks.

> Observação de execução: no Azure Boards deste entregável, **todos os itens foram alocados na iteração Sprint 3**, que é a sprint em curso. O planejamento original de release por sprint está preservado neste documento, na coluna "Sprint planejada".

---

## 1. Visão do roadmap

```text
   Sprint 1        Sprint 2         Sprint 3          Sprint 4
 04/08–12/08     13/08–25/08      26/08–09/09       10/09–12/09
 ───────────     ───────────      ───────────       ───────────
   R1              R2                R3                R4
 Fundação      Prevenção        Jornada           Valor para
 do produto    automática       inteligente       a clínica
 ───────────     ───────────      ───────────       ───────────
  37 pts         41 pts            47 pts            47 pts
 ██████████     ███████████      █████████████     █████████████
```

Total do backlog: **172 pontos** · Velocidade média planejada: **43 pontos/sprint**.

---

## 2. Releases e o que cada uma entrega

### R1 — Fundação (Sprint 1) · 37 pontos
**Entrega ao usuário:** o tutor cria conta, cadastra o pet e a plataforma já conversa por WhatsApp.

| Item | Prioridade | Pontos |
|---|---|---|
| PBI-27 Setup de arquitetura, ambientes e CI/CD | 1 | 5 |
| PBI-01 Cadastro e login do tutor | 1 | 5 |
| PBI-02 Consentimento LGPD e termos de uso | 1 | 3 |
| PBI-03 Cadastro do pet | 1 | 5 |
| PBI-06 Base de protocolos preventivos | 1 | 8 |
| PBI-10 Integração com a API do WhatsApp Business | 1 | 8 |
| PBI-11 Templates de mensagem aprovados | 1 | 3 |

**Marco:** canal de comunicação ativo e base de dados de protocolos carregada.

### R2 — Prevenção Automática (Sprint 2) · 41 pontos
**Entrega ao usuário:** calendário preventivo gerado automaticamente e lembretes chegando ao tutor.

| Item | Prioridade | Pontos |
|---|---|---|
| PBI-04 Registro e importação do histórico clínico e vacinal | 2 | 8 |
| PBI-07 Geração automática do calendário de cuidados | 1 | 8 |
| PBI-08 Agendador de lembretes | 1 | 5 |
| PBI-05 Linha do tempo longitudinal do pet | 2 | 5 |
| PBI-28 Segurança, LGPD e controle de acesso por perfil | 1 | 5 |
| PBI-24 Instrumentação de eventos rastreáveis | 2 | 5 |
| PBI-19 Registro de tratamento e posologia | 2 | 5 |

**Marco:** primeiro lembrete preventivo enviado de ponta a ponta.

### R3 — Jornada Inteligente (Sprint 3 — em curso) · 47 pontos
**Entrega ao usuário:** conversas de lembrete, triagem de sintomas e agendamento com personalização por IA.

| Item | Prioridade | Pontos |
|---|---|---|
| PBI-09 Confirmação e reagendamento pelo tutor | 2 | 5 |
| PBI-12 Fluxo conversacional de lembrete de vacina | 1 | 5 |
| PBI-15 Segmentação por perfil do pet | 1 | 8 |
| PBI-16 Geração de mensagens personalizadas por IA | 1 | 8 |
| PBI-13 Fluxo de triagem de sintomas | 2 | 8 |
| PBI-14 Fluxo de agendamento de consulta e retorno | 2 | 5 |
| PBI-17 Árvore de decisão por evento clínico | 2 | 8 |

**Marco:** jornada conversacional completa validada com usuários de teste.

### R4 — Valor para a Clínica (Sprint 4) · 47 pontos
**Entrega ao usuário:** painel da clínica, adesão terapêutica, KPIs e modelo de monetização.

| Item | Prioridade | Pontos |
|---|---|---|
| PBI-18 Score de risco e priorização de contato | 2 | 5 |
| PBI-22 Painel de pets e pendências preventivas | 2 | 8 |
| PBI-23 Fila de contato priorizada | 2 | 5 |
| PBI-20 Lembretes de dose e registro de adesão | 2 | 5 |
| PBI-21 Acompanhamento de condição crônica | 3 | 3 |
| PBI-25 Dashboard de KPIs do produto | 2 | 5 |
| PBI-26 Coleta de NPS pelo WhatsApp | 3 | 3 |
| PBI-29 Planos de assinatura para clínicas parceiras | 3 | 8 |
| PBI-30 Protótipo navegável e pitch de negócio | 1 | 5 |

**Marco:** entrega final do Challenge com demonstração e pitch.

---

## 3. Balanceamento de esforço entre sprints

| Sprint | Pontos | Desvio da média (43) | Capacidade (3 pessoas) | Horas planejadas |
|---|---|---|---|---|
| Sprint 1 | 37 | −6 (−14%) | ~180 h | 166 h |
| Sprint 2 | 41 | −2 (−5%) | ~198 h | 176 h |
| Sprint 3 | 47 | +4 (+9%) | ~198 h | 170 h |
| Sprint 4 | 47 | +4 (+9%) | ~198 h | 194 h |
| **Total** | **172** | — | — | **706 h** |

**Critérios usados no balanceamento**
- Sprints 1 e 2 recebem carga menor por conta da rampa de aprendizado do time e do tempo de setup de ambientes e aprovação de templates pela Meta.
- Nenhuma sprint ultrapassa 47 pontos, mantendo variação de no máximo ±14% em torno da média.
- Itens de prioridade 1 concentram-se nas duas primeiras releases, liberando as dependências das sprints seguintes.
- A Sprint 4 é curta em calendário, por isso concentra itens já destravados e de menor risco técnico, além do fechamento (protótipo e pitch).

---

## 4. Roadmap por épico ao longo das sprints

| Épico | S1 | S2 | S3 | S4 | Pontos |
|---|:--:|:--:|:--:|:--:|---:|
| E1 Onboarding e Perfil Longitudinal | 13 | 13 | — | — | 26 |
| E2 Motor de Cuidado Preventivo | 8 | 13 | 5 | — | 26 |
| E3 Jornada Conversacional no WhatsApp | 11 | — | 18 | — | 29 |
| E4 IA de Personalização e Priorização | — | — | 24 | 5 | 29 |
| E5 Adesão Terapêutica e Crônicos | — | 5 | — | 8 | 13 |
| E6 Painel da Clínica e Dados | — | 5 | — | 21 | 26 |
| E7 Plataforma, Segurança e Monetização | 5 | 5 | — | 13 | 23 |
| **Total** | **37** | **41** | **47** | **47** | **172** |

---

## 5. Dependências que determinam a ordem das releases

| Dependência | Impacto no roadmap |
|---|---|
| PBI-27 (arquitetura e CI/CD) precede todo o desenvolvimento | Primeiro item da Sprint 1 |
| PBI-10 e PBI-11 (WhatsApp e templates) precedem qualquer fluxo conversacional | Antecipados para a Sprint 1 por risco de aprovação externa |
| PBI-06 e PBI-04 alimentam PBI-07 (calendário) | Protocolos na S1, histórico e calendário na S2 |
| PBI-07 e PBI-08 precedem os lembretes conversacionais | Habilitam a R3 |
| PBI-15 precede PBI-16 (a IA precisa do segmento do pet) | Ambos na S3, em sequência |
| PBI-13 e PBI-15 alimentam PBI-17 e este alimenta PBI-18 | Corta S3 → S4 |
| PBI-22 e PBI-25 precedem PBI-30 (pitch e demonstração) | Fecha a S4 |

---

## 6. Riscos do plano de release

| Risco | Probabilidade | Impacto | Mitigação |
|---|---|---|---|
| Atraso na aprovação de templates pela Meta | Média | Alto | Submissão logo na S1 e fallback com templates genéricos aprovados |
| Qualidade das respostas da IA abaixo do esperado | Média | Alto | Base de mensagens revisadas manualmente como alternativa |
| Histórico vacinal incompleto do pet | Alta | Médio | Registro manual e revisão pelo tutor na importação |
| Sprint 4 curta em calendário | Alta | Médio | Escopo da S4 com itens destravados e prioridade 3 removíveis |

---

## 7. Arquivos de importação para o Azure Boards

- `clyvovet-backlog-azure-boards-v2.csv` — 7 épicos, 14 features e 30 PBIs, com descrição em formato de história de usuário, critérios de aceite, prioridade e esforço, todos na iteração **Clyvo Vet\Sprint 3**.
- `clyvovet-tasks-todas-sprints.csv` — 113 tarefas (706 horas) cobrindo os 30 PBIs, com atividade e horas restantes, também na iteração **Clyvo Vet\Sprint 3**.

**Passo a passo**
1. Confirme o processo **Scrum** em Project Settings → Overview.
2. Crie a iteração `Sprint 3` em Project Settings → Project configuration → Iterations e defina-a como a atual.
3. Boards → Backlogs → **Import Work Items** → envie `clyvovet-backlog-azure-boards-v2.csv`.
4. Ligue a hierarquia arrastando cada Feature para seu Epic e cada PBI para sua Feature (a coluna *Parent Title* indica o pai).
5. Importe `clyvovet-tasks-todas-sprints.csv` e vincule cada Task ao PBI indicado em *Parent Title*.
6. Ordene o backlog conforme a ordem das releases deste documento.
