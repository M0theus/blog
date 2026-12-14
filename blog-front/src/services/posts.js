export async function obterPostPorSlug(slug) {
  const resposta = await fetch(`${process.env.API_URL}/posts/${encodeURIComponent(slug)}`, {
    next: {
      revalidate: 300,
      tags: ['posts', `post:${slug}`],
    },
  });

  if (resposta.status === 404) {
    return null;
  }

  if (!resposta.ok) {
    throw new Error(`A API respondeu ${resposta.status} ao buscar o post "${slug}".`);
  }

  return resposta.json();
}
