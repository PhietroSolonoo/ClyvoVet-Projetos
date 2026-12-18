const{calcularSinais}=require("./rules.js");

const ACOES_POR_SINAL={
  vacina_vencida:"Recomendamos agendar a vacinação o quanto antes.",
  vacina_proxima:"Fique atento: uma dose de vacina está próxima do vencimento.",
  consulta_atrasada:"Recomendamos agendar um check-up de rotina.",
  comportamento_alerta:"Esse sintoma merece atenção — recomendamos agendar uma consulta para avaliação."
};

function montarContextoPet(pet){

  return`Pet: ${pet.nome}, ${pet.especie}, raça ${pet.raca}, ${pet.idadeAnos} anos, ${pet.pesoKg}kg.
Tutor: ${pet.tutor}.
Vacinas: ${JSON.stringify(pet.vacinas)}
Consultas: ${JSON.stringify(pet.consultas)}
Medicamentos: ${JSON.stringify(pet.medicamentos)}
Observações de comportamento: ${JSON.stringify(pet.comportamento)}`;

}

function montarPromptRecomendacao(pet,sinais){

  const listaSinais=sinais.length>0
    ?sinais.map(sinal=>`- (${sinal.nivel}) ${sinal.detalhe}`).join("\n")
    :"- Nenhum sinal de urgência identificado pelo motor de regras.";

  return`${montarContextoPet(pet)}

Sinais identificados pelo motor de regras:
${listaSinais}

Escreva uma recomendação curta (até 4 frases), em linguagem simples para o tutor,
priorizando o sinal mais urgente e sugerindo o próximo passo (ex: agendar consulta,
aplicar vacina). Não faça diagnóstico, apenas oriente o próximo passo.`;

}

function montarPromptPergunta(pet,pergunta){

  return`${montarContextoPet(pet)}

Pergunta do tutor: "${pergunta}"

Responda em até 3 frases, com base apenas nos dados acima. Se a resposta exigir
avaliação clínica, oriente o tutor a agendar uma consulta em vez de arriscar um
diagnóstico.`;

}

function recomendacaoSimulada(pet,sinais){

  if(sinais.length===0){
    return`${pet.nome} está com os cuidados em dia. Nenhuma ação urgente no momento — continue com os check-ups de rotina.`;
  }

  const sinalMaisUrgente=sinais.find(sinal=>sinal.nivel==="alto")||sinais[0];
  const acao=ACOES_POR_SINAL[sinalMaisUrgente.tipo]||"Recomendamos contato com a clínica.";
  const detalheSemPontoFinal=sinalMaisUrgente.detalhe.replace(/\.$/,"");

  return`${pet.nome}: ${detalheSemPontoFinal}. ${acao}`;

}

function normalizarPergunta(pergunta){

  return pergunta
    .toLowerCase()
    .normalize("NFD")
    .replace(/[̀-ͯ]/g,"");

}

function respostaSimuladaVacina(pet,sinais){

  const sinalVacina=sinais.find(sinal=>sinal.tipo==="vacina_vencida")
    ||sinais.find(sinal=>sinal.tipo==="vacina_proxima");

  if(sinalVacina){
    return`${pet.nome}: ${sinalVacina.detalhe}. ${ACOES_POR_SINAL[sinalVacina.tipo]}`;
  }

  if(pet.vacinas.length===0){
    return`Não encontramos vacinas registradas para ${pet.nome}. Fale com a equipe da clínica.`;
  }

  const proximaVacina=[...pet.vacinas].sort(
    (a,b)=>new Date(a.proximaDoseEm)-new Date(b.proximaDoseEm)
  )[0];

  return`A próxima dose de ${pet.nome} é ${proximaVacina.nome}, prevista para ${proximaVacina.proximaDoseEm}.`;

}

function respostaSimuladaConsulta(pet,sinais){

  const sinalConsulta=sinais.find(sinal=>sinal.tipo==="consulta_atrasada");

  if(sinalConsulta){
    return`${pet.nome}: ${sinalConsulta.detalhe}. ${ACOES_POR_SINAL.consulta_atrasada}`;
  }

  const ultimaConsulta=pet.consultas[pet.consultas.length-1];

  if(!ultimaConsulta){
    return`Não encontramos consultas registradas para ${pet.nome}.`;
  }

  return`A última consulta de ${pet.nome} foi em ${ultimaConsulta.data} (${ultimaConsulta.motivo}), e os check-ups estão em dia.`;

}

function respostaSimulada(pet,pergunta){

  const perguntaNormalizada=normalizarPergunta(pergunta);
  const sinais=calcularSinais(pet);

  if(perguntaNormalizada.includes("vacina")){
    return respostaSimuladaVacina(pet,sinais);
  }

  if(perguntaNormalizada.includes("consulta")||perguntaNormalizada.includes("check-up")||perguntaNormalizada.includes("checkup")){
    return respostaSimuladaConsulta(pet,sinais);
  }

  return`(modo simulado — configure OPENAI_API_KEY para respostas geradas por IA) `+
    `Com base no histórico de ${pet.nome}, não temos uma resposta automática para `+
    `"${pergunta}". Recomendamos falar com a equipe da clínica para uma orientação segura.`;

}

async function chamarLLM(prompt){

  const resposta=await fetch("https://api.openai.com/v1/chat/completions",{
    method:"POST",
    headers:{
      "Content-Type":"application/json",
      "Authorization":`Bearer ${process.env.OPENAI_API_KEY}`
    },
    body:JSON.stringify({
      model:process.env.OPENAI_MODEL||"gpt-4o-mini",
      messages:[
        {
          role:"system",
          content:"Você é um assistente de cuidados veterinários da ClyvoVet. Seja objetivo e empático, e nunca substitua o diagnóstico de um veterinário."
        },
        {role:"user",content:prompt}
      ]
    })
  });

  const dados=await resposta.json();

  return dados.choices?.[0]?.message?.content;

}

async function gerarRecomendacao(pet,sinais){

  if(!process.env.OPENAI_API_KEY){
    return recomendacaoSimulada(pet,sinais);
  }

  try{

    const prompt=montarPromptRecomendacao(pet,sinais);
    const textoGerado=await chamarLLM(prompt);

    return textoGerado||recomendacaoSimulada(pet,sinais);

  }catch(erro){

    console.log("Falha ao chamar a IA, usando fallback simulado:",erro.message);
    return recomendacaoSimulada(pet,sinais);

  }

}

async function responderPergunta(pet,pergunta){

  if(!process.env.OPENAI_API_KEY){
    return respostaSimulada(pet,pergunta);
  }

  try{

    const prompt=montarPromptPergunta(pet,pergunta);
    const textoGerado=await chamarLLM(prompt);

    return textoGerado||respostaSimulada(pet,pergunta);

  }catch(erro){

    console.log("Falha ao chamar a IA, usando fallback simulado:",erro.message);
    return respostaSimulada(pet,pergunta);

  }

}

module.exports={gerarRecomendacao,responderPergunta};
