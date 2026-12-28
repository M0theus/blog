'use server';

import { updateTag } from 'next/cache';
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

function idValido(id) {
  return Number.isSafeInteger(id) && id > 0;
}

function atualizarSitePublico() {
  updateTag('posts');
}

function mensagemDeErro(status, dados) {
  if (status === 400) return Object.values(dados?.errors ?? {})[0]?.[0] ?? 'Pedido inválido.';
  if (status === 403) return 'Só o Admin pode fazer isso.';
  if (status === 404) return 'Este post não existe mais.';
  return 'Não foi possível falar com o servidor. Tente de novo.';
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
  if (!idValido(id)) return { ...estadoAnterior, erros: {}, erroGeral: mensagemDeErro(404) };

  const campos = lerCampos(formData);
  const querPublicar = formData.get('intencao') === 'publicar';

  const { status, dados } = await enviarAoPainel(`/painel/posts/${id}`, {
    metodo: 'PUT',
    corpo: campos,
  });

  if (status === 400 && dados?.errors) {
    return { ...estadoAnterior, erros: dados.errors, erroGeral: null };
  }

  if (status === 404) {
    return { ...estadoAnterior, erros: {}, erroGeral: mensagemDeErro(404) };
  }

  if (status !== 200 || dados?.id !== id) {
    return { ...estadoAnterior, erros: {}, erroGeral: ERRO_DE_CONEXAO };
  }

  let post = dados;

  if (querPublicar) {
    const publicacao = await enviarAoPainel(`/painel/posts/${id}/publicar`);

    if (publicacao.status !== 200 || publicacao.dados?.id !== id) {
      return {
        post,
        erros: {},
        erroGeral: `Salvo, mas não publicado: ${mensagemDeErro(publicacao.status, publicacao.dados)}`,
        salvoEm: new Date().toISOString(),
      };
    }

    post = publicacao.dados;
  }

  if (post.status === 'Publicado') atualizarSitePublico();

  return { post, erros: {}, erroGeral: null, salvoEm: new Date().toISOString() };
}

async function mudarEstado(id, acao) {
  if (!idValido(id)) return { erro: mensagemDeErro(404) };

  const { status, dados } = await enviarAoPainel(`/painel/posts/${id}/${acao}`);

  if (status !== 200) return { erro: mensagemDeErro(status, dados) };

  atualizarSitePublico();
  return { erro: null };
}

export async function publicarPost(id) {
  return mudarEstado(id, 'publicar');
}

export async function despublicarPost(id) {
  return mudarEstado(id, 'despublicar');
}

export async function destacarPost(id) {
  return mudarEstado(id, 'destaque');
}

export async function excluirPost(id) {
  if (!idValido(id)) return { erro: mensagemDeErro(404) };

  const { status, dados } = await enviarAoPainel(`/painel/posts/${id}`, { metodo: 'DELETE' });

  if (status !== 200) return { erro: mensagemDeErro(status, dados) };

  if (dados?.estavaPublicado) atualizarSitePublico();
  redirect('/painel');
}
