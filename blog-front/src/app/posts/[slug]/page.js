import { notFound } from 'next/navigation';
import AberturaDoPost from '@/components/post/AberturaDoPost';
import ConteudoDoPost from '@/components/post/ConteudoDoPost';
import RegistroDeLeitura from '@/components/post/RegistroDeLeitura';
import Sumario from '@/components/post/Sumario';
import { extrairTitulos } from '@/lib/markdown/extrairTitulos';
import { obterPostPorSlug } from '@/services/posts';
import styles from './page.module.css';

export const revalidate = 300;

export async function generateStaticParams() {
  return [];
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
              <li key={tema.slug} className={styles.tag}>
                #{tema.slug}
              </li>
            ))}
          </ul>
        </article>
      </div>

      <RegistroDeLeitura slug={post.slug} />
    </main>
  );
}
