'use server';

import { redirect } from 'next/navigation';
import { enviarAoPainel } from '@/lib/painel';

const ERRO_GERAL = 'Não foi possível salvar agora. Seu texto continua aqui: tente de novo.';

function lerCampos(formData) {
  return {
    titulo: String(formData.get('titulo') ?? ''),
    linhaFina: String(formData.get('linhaFina') ?? ''),
    temaPrincipalId: Number(formData.get('temaPrincipalId')) || 0,
    conteudo: String(formData.get('conteudo') ?? ''),
  };
}

export async function criarPost(_estadoAnterior, formData) {
  const campos = lerCampos(formData);
  const { status, dados } = await enviarAoPainel('/painel/posts', { corpo: campos });

  if (status === 400 && dados?.errors) {
    return { campos, erros: dados.errors, erroGeral: null };
  }

  if (status !== 201 || typeof dados?.slug !== 'string') {
    return { campos, erros: {}, erroGeral: ERRO_GERAL };
  }

  redirect(`/painel?criado=${encodeURIComponent(dados.slug)}`);
}
