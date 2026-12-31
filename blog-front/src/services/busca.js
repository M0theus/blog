import { buscarNaApi } from '@/lib/api';

export async function buscarPosts({ q, tema }) {
  const parametros = new URLSearchParams();
  if (q) parametros.set('q', q);
  if (tema) parametros.set('tema', tema);

  const resultado = await buscarNaApi(`/busca?${parametros}`, { tags: ['posts'] });
  return resultado ?? { total: 0, posts: [] };
}
