import { DURANTE_O_BUILD } from '@/lib/api';
import { site } from '@/lib/site';
import { obterArquivo } from '@/services/arquivo';

async function listarPosts() {
  try {
    const { anos } = await obterArquivo();
    return anos.flatMap((ano) => ano.posts);
  } catch (erro) {
    if (DURANTE_O_BUILD) return [];
    throw erro;
  }
}

export default async function sitemap() {
  const posts = await listarPosts();
  const maisRecente = posts[0]?.publicadoEm;

  return [
    { url: `${site.url}/`, lastModified: maisRecente, changeFrequency: 'weekly', priority: 1 },
    { url: `${site.url}/arquivo`, lastModified: maisRecente, changeFrequency: 'weekly', priority: 0.8 },
    { url: `${site.url}/sobre`, changeFrequency: 'yearly', priority: 0.5 },
    ...posts.map((post) => ({
      url: `${site.url}/posts/${post.slug}`,
      lastModified: post.publicadoEm,
      changeFrequency: 'monthly',
      priority: 0.7,
    })),
  ];
}
