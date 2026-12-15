import { buscarNaApi } from '@/lib/api';

export function obterPostPorSlug(slug) {
  return buscarNaApi(`/posts/${encodeURIComponent(slug)}`, { tags: ['posts', `post:${slug}`] });
}

export function obterDestaque() {
  return buscarNaApi('/posts/destaque', { tags: ['posts'] });
}

export async function obterPostsRecentes(limite) {
  return (await buscarNaApi(`/posts?limite=${limite}`, { tags: ['posts'] })) ?? [];
}
