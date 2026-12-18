require("dotenv").config();

const express=require("express");
const cors=require("cors");

const pets=require("./pets.json");
const{calcularSinais}=require("./rules.js");
const{gerarRecomendacao,responderPergunta}=require("./ai.js");

const app=express();

app.use(cors());
app.use(express.json());

app.get("/pets",(req,res)=>{

  const resumo=pets.map(pet=>({
    id:pet.id,
    nome:pet.nome,
    especie:pet.especie,
    tutor:pet.tutor
  }));

  res.json(resumo);

});

app.get("/pets/:id",(req,res)=>{

  const pet=pets.find(p=>p.id===req.params.id);

  if(!pet){

    return res.status(404).json({
      erro:"Pet não encontrado"
    });

  }

  res.json(pet);

});

app.get("/pets/:id/cuidados",async(req,res)=>{

  const pet=pets.find(p=>p.id===req.params.id);

  if(!pet){

    return res.status(404).json({
      erro:"Pet não encontrado"
    });

  }

  const sinais=calcularSinais(pet);
  const recomendacao=await gerarRecomendacao(pet,sinais);

  res.json({
    petId:pet.id,
    sinais,
    recomendacao
  });

});

app.post("/assistente/perguntar",async(req,res)=>{

  const{petId,pergunta}=req.body;

  const pet=pets.find(p=>p.id===petId);

  if(!pet){

    return res.status(404).json({
      erro:"Pet não encontrado"
    });

  }

  if(!pergunta){

    return res.status(400).json({
      erro:"Informe o campo 'pergunta'"
    });

  }

  const resposta=await responderPergunta(pet,pergunta);

  res.json({resposta});

});

app.listen(process.env.PORT||3000,()=>{

  console.log("Servidor iniciado");

});
