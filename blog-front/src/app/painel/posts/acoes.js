'use server';

import { redirect } from 'next/navigation';
import { enviarAoPainel } from '@/lib/painel';

const ERRO_DE_CONEXAO = 'Não foi possível salvar agora. Seu texto continua aqui: tente de novo.';

function lerCampos(formData) {
  return {
    titulo: String(formData.get('titulo') ?? ''),
    linhaFina: String(formData.get('linhaFina') ?? ''),
    temaPrincipalId: Number(formData.get('temaPrincipalId')) || 0,
    conteudo: String(formData.get('conteudo') ?? '').replace(/\r\n?/g, '\n'),
  };
}

export async function criarPost(_estadoAnterior, formData) {
  const campos = lerCampos(formData);
  const { status, dados } = await enviarAoPainel('/painel/posts', { corpo: campos });

  if (status === 400 && dados?.errors) {
    return { campos, erros: dados.errors, erroGeral: null };
  }

  if (status !== 201 || !Number.isInteger(dados?.id)) {
    return { campos, erros: {}, erroGeral: ERRO_DE_CONEXAO };
  }

  redirect(`/painel/posts/${dados.id}/editar`);
}

export async function salvarPost(id, estadoAnterior, formData) {
  const campos = lerCampos(formData);
  const { status, dados } = await enviarAoPainel(`/painel/posts/${id}`, {
    metodo: 'PUT',
    corpo: campos,
  });

  if (status === 400 && dados?.errors) {
    return { ...estadoAnterior, erros: dados.errors, erroGeral: null };
  }

  if (status === 404) {
    return { ...estadoAnterior, erros: {}, erroGeral: 'Este post não existe mais.' };
  }

  if (status !== 200 || dados?.id !== id) {
    return { ...estadoAnterior, erros: {}, erroGeral: ERRO_DE_CONEXAO };
  }

  return { post: dados, erros: {}, erroGeral: null, salvoEm: new Date().toISOString() };
}
