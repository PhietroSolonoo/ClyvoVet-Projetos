# 🐾 ClyvoVet — Mastering Relational and Non-Relational Database

Modelagem, scripts de estrutura/carga e programação PL/SQL (procedures, functions e trigger) do banco de dados
do **ClyvoVet**, desenvolvidos para a disciplina **Mastering Relational and Non-Relational Database** —
Challenge FIAP, turma **2TDSPW**.

---

## 📋 Sumário

- [📖 Sobre](#-sobre)
- [🧱 Estrutura do diretório](#-estrutura-do-diretório)
- [🗄️ Modelo de dados](#️-modelo-de-dados)
- [🚀 Sprint 2](#-sprint-2)
- [🚀 Sprint 3](#-sprint-3)
- [▶️ Como executar os scripts](#️-como-executar-os-scripts)
- [👥 Equipe](#-equipe)

---

## 📖 Sobre

O banco de dados do ClyvoVet é implementado em **Oracle SQL** e dá suporte ao histórico de saúde de pets:
tutores, clínicas, veterinários, consultas, vacinas, medicamentos, exames e alertas preventivos. Cada sprint da
disciplina entrega um script `.sql` autocontido (estrutura + carga de dados + programação PL/SQL) e a
documentação em PDF com a evidência de execução.

---

## 🧱 Estrutura do diretório

```text
Mastering Relational and Non-Relational Database/
├── Sprint 2/
│   ├── clyvovetch.sql                 # Estrutura, carga e relatórios (JOIN/GROUP BY, cursores explícitos)
│   ├── Modelo_Relacional_ClyvoVet.pdf # Diagrama do modelo relacional (3FN)
│   └── ClyvoVetDBDocumento.pdf        # Documentação descritiva das tabelas
└── Sprint 3/
    ├── clyvovetch_sprint3.sql         # Script completo (Sprint 2 corrigida + novas demandas)
    └── 2TDSX_2024_Proj_BD.pdf         # Documentação com código comentado e prints de execução
```

---

## 🗄️ Modelo de dados

10 tabelas normalizadas até a 3ª Forma Normal:

| Tabela | Descrição |
|---|---|
| `TUTOR` | Responsáveis pelos pets (CPF e e-mail únicos) |
| `PET` | Animais cadastrados, vinculados a um tutor |
| `CLINICA` | Clínicas veterinárias |
| `VETERINARIO` | Veterinários, vinculados a uma clínica |
| `CONSULTA` | Consultas de um pet com um veterinário |
| `VACINA` | Vacinas aplicadas em um pet |
| `MEDICAMENTO` | Medicamentos prescritos, vinculados a um pet/consulta |
| `EXAME` | Exames realizados, vinculados a um pet/consulta |
| `ALERTA` | Alertas preventivos (vacina próxima, retorno pendente, etc.) |
| `ERRO_LOG` | Log de erros gerado pelas procedures |
| `TB_AUDITORIA` *(Sprint 3)* | Histórico de auditoria (INSERT/UPDATE/DELETE) sobre `PET` |

O diagrama completo está em `Sprint 2/Modelo_Relacional_ClyvoVet.pdf`.

---

## 🚀 Sprint 2

Entrega da estrutura inicial do banco, com:

- `CREATE TABLE` de todas as tabelas + `CREATE SEQUENCE` para geração de IDs.
- Procedures de INSERT para cada tabela, com validação de nome e tratamento de exceções
  (`DUP_VAL_ON_INDEX`, `VALUE_ERROR`, `OTHERS`) logadas em `ERRO_LOG`.
- Blocos de relatório com `JOIN` + `GROUP BY` + `ORDER BY` (consultas por pet, por veterinário, medicamentos
  ativos por pet).
- Quatro blocos com cursor explícito (anterior/atual/próximo, classificação de peso com sumarização numérica e
  por espécie, status das consultas, vacinas por pet, consultas por tipo com subtotal).

## 🚀 Sprint 3

Mantém e corrige o código da Sprint 2, e adiciona as novas demandas da disciplina:

- **Trigger de auditoria** (`TRG_AUDITORIA_PET`): grava em `TB_AUDITORIA` usuário, tipo de operação, data/hora
  e valores antigos/novos (`:OLD`/`:NEW`) a cada INSERT, UPDATE ou DELETE em `PET`.
- **Função 1** (`FUN_MONTA_JSON_PET`): converte manualmente dados relacionais (JOIN `PET` + `TUTOR`) em uma
  string JSON, por concatenação — sem `TO_JSON`, `JSON_OBJECT` ou qualquer função pronta de JSON do Oracle.
- **Função 2** (`FUN_VALIDA_CPF`): valida CPF implementando manualmente o algoritmo do dígito verificador
  (módulo 11), substituindo a ausência de validação da Sprint 2.
- **Procedimento 1** (`PRC_RELATORIO_JSON_PET_TUTOR`): relatório em JSON via JOIN, usando a Função 1.
- **Procedimento 2** (`PRC_RELATORIO_PESO_POR_ESPECIE`): soma manual (sem `SUM`/`GROUP BY`/`ROLLUP`/`CUBE`) por
  combinação de categorias (espécie + tutor), com subtotal por espécie e total geral.

Cada função e procedimento trata no mínimo 3 exceções distintas, com evidências de execução documentadas em
`Sprint 3/2TDSX_2024_Proj_BD.pdf`.

---

## ▶️ Como executar os scripts

**Pré-requisitos:** um banco Oracle (Oracle Database Free/XE, ou qualquer instância acessível) e um cliente SQL
(`sqlplus`, Oracle SQL Developer ou Live SQL).

1. Abra o script desejado (`clyvovetch.sql` ou `clyvovetch_sprint3.sql`) no cliente escolhido.
2. Execute o script inteiro — a seção de limpeza no topo dropa todos os objetos antes de recriá-los, então ele
   pode ser rodado quantas vezes forem necessárias.
3. Acompanhe a saída (`DBMS_OUTPUT`) para ver os relatórios, as demonstrações da trigger e os testes de
   tratamento de exceção.

---

## 👥 Equipe

| Nome | RM |
|---|---|
| Gustavo Barrios de Araújo | RM563358 |
| Matheus Almeida Ribeiro | RM562980 |
| Phietro Solon Oliveira | RM563842 |
