import 'server-only';
import { redirect } from 'next/navigation';
import { lerSessao } from './sessao';

export async function buscarNoPainel(caminho) {
  const sessao = await lerSessao();
  if (!sessao) redirect('/entrar?de=/painel');

  const resposta = await fetch(`${process.env.API_URL}${caminho}`, {
    headers: { Authorization: `Bearer ${sessao.token}` },
    cache: 'no-store',
    signal: AbortSignal.timeout(30000),
  });

  if (resposta.status === 401) {
    redirect('/entrar?expirou=1');
  }

  if (resposta.status === 404) {
    return null;
  }

  if (!resposta.ok) {
    throw new Error(`A API respondeu ${resposta.status} em ${caminho}.`);
  }

  return resposta.json();
}

export async function enviarAoPainel(caminho, { metodo = 'POST', corpo } = {}) {
  const sessao = await lerSessao();
  if (!sessao) redirect('/entrar?expirou=1');

  let resposta;
  try {
    resposta = await fetch(`${process.env.API_URL}${caminho}`, {
      method: metodo,
      headers: {
        Authorization: `Bearer ${sessao.token}`,
        ...(corpo ? { 'Content-Type': 'application/json' } : {}),
      },
      body: corpo ? JSON.stringify(corpo) : undefined,
      cache: 'no-store',
      signal: AbortSignal.timeout(30000),
    });
  } catch {
    return { status: 0, dados: null };
  }

  if (resposta.status === 401) {
    redirect('/entrar?expirou=1');
  }

  const dados = await resposta.json().catch(() => null);
  return { status: resposta.status, dados };
}
