const API="http://localhost:3000";

async function carregarPets(){

  const resposta=await fetch(`${API}/pets`);
  const pets=await resposta.json();

  const seletor=document.getElementById("seletorPet");

  pets.forEach(pet=>{

    const opcao=document.createElement("option");
    opcao.value=pet.id;
    opcao.innerText=`${pet.nome} (${pet.especie}) - tutor: ${pet.tutor}`;

    seletor.appendChild(opcao);

  });

  if(pets.length>0){
    carregarCuidados(pets[0].id);
  }

}

async function carregarCuidados(petId){

  document.getElementById("recomendacao").innerText="Carregando recomendação...";
  document.getElementById("sinais").innerHTML="";
  document.getElementById("respostaAssistente").innerText="";

  const resposta=await fetch(`${API}/pets/${petId}/cuidados`);
  const dados=await resposta.json();

  const listaSinais=document.getElementById("sinais");

  if(dados.sinais.length===0){

    listaSinais.innerHTML="<div class='sinal medio'>Nenhum sinal de atenção identificado.</div>";

  }else{

    dados.sinais.forEach(sinal=>{

      const linha=document.createElement("div");
      linha.className=`sinal ${sinal.nivel}`;
      linha.innerText=sinal.detalhe;

      listaSinais.appendChild(linha);

    });

  }

  document.getElementById("recomendacao").innerText=dados.recomendacao;

}

async function perguntarAoAssistente(){

  const petId=document.getElementById("seletorPet").value;
  const pergunta=document.getElementById("campoPergunta").value;

  if(!pergunta){
    return;
  }

  document.getElementById("respostaAssistente").innerText="Pensando...";

  const resposta=await fetch(`${API}/assistente/perguntar`,{
    method:"POST",
    headers:{"Content-Type":"application/json"},
    body:JSON.stringify({petId,pergunta})
  });

  const dados=await resposta.json();

  document.getElementById("respostaAssistente").innerText=dados.resposta||dados.erro;

}

document.getElementById("seletorPet").addEventListener(
  "change",
  evento=>carregarCuidados(evento.target.value)
);

document.getElementById("botaoPerguntar").addEventListener(
  "click",
  perguntarAoAssistente
);

carregarPets();
