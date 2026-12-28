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

  if (!resposta.ok) {
    throw new Error(`A API respondeu ${resposta.status} em ${caminho}.`);
  }

  return resposta.json();
}
