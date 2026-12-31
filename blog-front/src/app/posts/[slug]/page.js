import Link from 'next/link';
import { notFound } from 'next/navigation';
import { montarEnderecoDaBusca } from '@/app/busca/endereco';
import AberturaDoPost from '@/components/post/AberturaDoPost';
import ConteudoDoPost from '@/components/post/ConteudoDoPost';
import RegistroDeLeitura from '@/components/post/RegistroDeLeitura';
import Sumario from '@/components/post/Sumario';
import { extrairTitulos } from '@/lib/markdown/extrairTitulos';
import { site } from '@/lib/site';
import { obterPostPorSlug } from '@/services/posts';
import styles from './page.module.css';

export const revalidate = 300;

export async function generateStaticParams() {
  return [];
}

export async function generateMetadata({ params }) {
  const { slug } = await params;
  const post = await obterPostPorSlug(slug);

  if (!post) {
    return {};
  }

  return {
    title: post.titulo,
    description: post.linhaFina,
    alternates: {
      canonical: `/posts/${post.slug}`,
    },
    openGraph: {
      type: 'article',
      locale: 'pt_BR',
      siteName: site.nome,
      url: `/posts/${post.slug}`,
      title: post.titulo,
      description: post.linhaFina,
      publishedTime: post.publicadoEm,
      authors: [post.autor.nome],
      tags: post.temas.map((tema) => tema.nome),
    },
    twitter: {
      card: 'summary_large_image',
      title: post.titulo,
      description: post.linhaFina,
    },
  };
}

export default async function PaginaDoPost({ params }) {
  const { slug } = await params;
  const post = await obterPostPorSlug(slug);

  if (!post) {
    notFound();
  }

  const titulos = extrairTitulos(post.conteudo);

  return (
    <main className={styles.pagina}>
      <AberturaDoPost post={post} />

      <div className={styles.corpo}>
        {titulos.length > 0 && (
          <aside className={styles.lateral}>
            <Sumario titulos={titulos} />
          </aside>
        )}

        <article className={styles.artigo}>
          <ConteudoDoPost markdown={post.conteudo} />

          <ul className={styles.tags} aria-label="Temas">
            {post.temas.map((tema) => (
              <li key={tema.slug}>
                <Link href={montarEnderecoDaBusca({ tema: tema.slug })} className={styles.tag}>
                  #{tema.slug}
                </Link>
              </li>
            ))}
          </ul>
        </article>
      </div>

      <RegistroDeLeitura slug={post.slug} />
    </main>
  );
}
