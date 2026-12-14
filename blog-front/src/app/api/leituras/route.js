const FORMATO_DO_SLUG = /^[a-z0-9]+(?:-[a-z0-9]+)*$/;
const TAMANHO_MAXIMO = 200;

function responder(status) {
  return new Response(null, { status });
}

export async function POST(request) {
  let slug;

  try {
    ({ slug } = await request.json());
  } catch {
    return responder(400);
  }

  if (typeof slug !== 'string' || slug.length > TAMANHO_MAXIMO || !FORMATO_DO_SLUG.test(slug)) {
    return responder(400);
  }

  try {
    const resposta = await fetch(`${process.env.API_URL}/posts/${slug}/leituras`, {
      method: 'POST',
      cache: 'no-store',
    });

    if (resposta.ok) return responder(204);
    return responder(resposta.status === 404 ? 404 : 502);
  } catch {
    return responder(502);
  }
}
