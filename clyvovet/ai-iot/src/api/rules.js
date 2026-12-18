const DIAS_LIMITE_VACINA_PROXIMA=30;
const DIAS_LIMITE_CONSULTA_ATRASADA=180;

const PALAVRAS_ALERTA_COMPORTAMENTO=[
  "apatico",
  "apatica",
  "sem apetite",
  "vomito",
  "letargia",
  "sangue"
];

function normalizarTexto(texto){

  return texto
    .toLowerCase()
    .normalize("NFD")
    .replace(/[̀-ͯ]/g,"");

}

function diasEntre(dataInicial,dataFinal){

  const umDiaEmMs=1000*60*60*24;

  return Math.round(
    (dataFinal.getTime()-dataInicial.getTime())/umDiaEmMs
  );

}

function calcularSinaisVacina(pet,hoje){

  const sinais=[];

  pet.vacinas.forEach(vacina=>{

    const proximaDose=new Date(vacina.proximaDoseEm);
    const diasParaVencer=diasEntre(hoje,proximaDose);

    if(diasParaVencer<0){

      sinais.push({
        tipo:"vacina_vencida",
        nivel:"alto",
        detalhe:`${vacina.nome} venceu em ${vacina.proximaDoseEm}`
      });

    }else if(diasParaVencer<=DIAS_LIMITE_VACINA_PROXIMA){

      sinais.push({
        tipo:"vacina_proxima",
        nivel:"medio",
        detalhe:`${vacina.nome} vence em ${vacina.proximaDoseEm}`
      });

    }

  });

  return sinais;

}

function calcularSinalConsulta(pet,hoje){

  const ultimaConsulta=pet.consultas[pet.consultas.length-1];

  if(!ultimaConsulta){
    return null;
  }

  const diasDesde=diasEntre(new Date(ultimaConsulta.data),hoje);

  if(diasDesde<=DIAS_LIMITE_CONSULTA_ATRASADA){
    return null;
  }

  return{
    tipo:"consulta_atrasada",
    nivel:"medio",
    detalhe:`Última consulta há ${diasDesde} dias (${ultimaConsulta.motivo})`
  };

}

function calcularSinaisComportamento(pet){

  const sinais=[];

  pet.comportamento.forEach(registro=>{

    const observacaoNormalizada=normalizarTexto(registro.observacao);

    const encontrouAlerta=PALAVRAS_ALERTA_COMPORTAMENTO.some(
      palavra=>observacaoNormalizada.includes(palavra)
    );

    if(encontrouAlerta){

      sinais.push({
        tipo:"comportamento_alerta",
        nivel:"alto",
        detalhe:registro.observacao
      });

    }

  });

  return sinais;

}

function calcularSinais(pet,hoje=new Date()){

  const sinalConsulta=calcularSinalConsulta(pet,hoje);

  return[
    ...calcularSinaisVacina(pet,hoje),
    ...(sinalConsulta?[sinalConsulta]:[]),
    ...calcularSinaisComportamento(pet)
  ];

}

module.exports={calcularSinais};
