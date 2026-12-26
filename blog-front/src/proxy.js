import { NextResponse } from 'next/server';

const COOKIE_DA_SESSAO = 'dql_sessao';

export function proxy(request) {
  if (request.cookies.has(COOKIE_DA_SESSAO)) {
    return NextResponse.next();
  }

  const login = new URL('/entrar', request.url);
  login.searchParams.set('de', request.nextUrl.pathname);
  return NextResponse.redirect(login);
}

export const config = {
  matcher: ['/painel/:path*'],
};
