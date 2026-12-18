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
