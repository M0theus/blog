'use server';

import { redirect } from 'next/navigation';
import { apagarSessao, destinoSeguro, salvarSessao } from '@/lib/sessao';

const FALHOU = 'Não foi possível entrar agora. Tente de novo.';

export async function entrar(_estadoAnterior, formData) {
  const email = String(formData.get('email') ?? '').trim();
  const senha = String(formData.get('senha') ?? '');
  const destino = destinoSeguro(formData.get('de'));

  if (!email || !senha) {
    return { erro: 'Preencha o e-mail e a senha.', email };
  }

  if (email.length > 254 || senha.length > 200) {
    return { erro: 'E-mail ou senha incorretos.', email };
  }

  let resposta;
  try {
    resposta = await fetch(`${process.env.API_URL}/auth/login`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ email, senha }),
      cache: 'no-store',
      signal: AbortSignal.timeout(30000),
    });
  } catch {
    return { erro: 'Não foi possível falar com o servidor. Tente de novo.', email };
  }

  if (resposta.status === 401) {
    return { erro: 'E-mail ou senha incorretos.', email };
  }

  if (resposta.status === 429) {
    return { erro: 'Muitas tentativas. Espere um minuto e tente de novo.', email };
  }

  if (!resposta.ok) {
    return { erro: FALHOU, email };
  }

  let sessao;
  try {
    sessao = await resposta.json();
  } catch {
    return { erro: FALHOU, email };
  }

  if (!sessao?.token || Number.isNaN(Date.parse(sessao.expiraEm))) {
    return { erro: FALHOU, email };
  }

  await salvarSessao(sessao.token, sessao.expiraEm);

  redirect(destino);
}

export async function sair() {
  await apagarSessao();
  redirect('/');
}
