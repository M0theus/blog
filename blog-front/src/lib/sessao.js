import 'server-only';
import { cookies } from 'next/headers';

export const COOKIE_DA_SESSAO = 'dql_sessao';

export async function salvarSessao(token, expiraEm) {
  const loja = await cookies();

  loja.set(COOKIE_DA_SESSAO, token, {
    httpOnly: true,
    secure: process.env.NODE_ENV === 'production',
    sameSite: 'lax',
    path: '/',
    expires: new Date(expiraEm),
  });
}

export async function lerSessao() {
  const loja = await cookies();
  const token = loja.get(COOKIE_DA_SESSAO)?.value;
  if (!token) return null;

  try {
    const [, conteudo] = token.split('.');
    const dados = JSON.parse(Buffer.from(conteudo, 'base64url').toString('utf8'));

    if (typeof dados.exp !== 'number' || dados.exp * 1000 <= Date.now()) return null;
    if (typeof dados.name !== 'string' || typeof dados.role !== 'string') return null;

    return { token, nome: dados.name, papel: dados.role };
  } catch {
    return null;
  }
}

export async function apagarSessao() {
  const loja = await cookies();
  loja.delete(COOKIE_DA_SESSAO);
}

export function destinoSeguro(de) {
  if (typeof de === 'string' && /^\/painel(\/[a-z0-9\-/]*)?$/.test(de)) return de;
  return '/painel';
}
