import { notFound } from 'next/navigation';
import ConteudoDoPost from '@/components/post/ConteudoDoPost';
import { obterPostPorSlug } from '@/services/posts';

export const revalidate = 300;

export async function generateStaticParams() {
  return [];
}

const formatoData = new Intl.DateTimeFormat('pt-BR', {
  day: '2-digit',
  month: 'short',
  year: 'numeric',
  timeZone: 'America/Fortaleza',
});

export default async function PaginaDoPost({ params }) {
  const { slug } = await params;
  const post = await obterPostPorSlug(slug);

  if (!post) {
    notFound();
  }

  const meta = [
    post.temaPrincipal?.nome,
    `${post.tempoLeituraMin} min`,
    formatoData.format(new Date(post.publicadoEm)),
  ].filter(Boolean);

  return (
    <main style={{ maxWidth: 720, margin: '0 auto', padding: '48px 20px' }}>
      <p>{meta.join(' · ')}</p>

      <h1>{post.titulo}</h1>

      <p>{post.linhaFina}</p>

      <p>por {post.autor.nome}</p>

      <hr />

      <ConteudoDoPost markdown={post.conteudo} />
    </main>
  );
}
