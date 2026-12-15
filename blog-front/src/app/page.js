import CartaoDestaque from '@/components/home/CartaoDestaque';
import ListaDePosts from '@/components/home/ListaDePosts';
import TemasDoBlog from '@/components/home/TemasDoBlog';
import { DURANTE_O_BUILD } from '@/lib/api';
import { formatarMesAtual } from '@/lib/datas';
import { obterDestaque, obterPostsRecentes } from '@/services/posts';
import { obterTemas } from '@/services/temas';
import styles from './page.module.css';

export const revalidate = 300;

const POSTS_NA_LISTA = 6;

async function carregarHome() {
  try {
    const [destaque, recentes, temas] = await Promise.all([
      obterDestaque(),
      obterPostsRecentes(POSTS_NA_LISTA + 1),
      obterTemas(),
    ]);

    const ultimos = recentes.filter((post) => post.slug !== destaque?.slug).slice(0, POSTS_NA_LISTA);

    return { destaque, ultimos, temas };
  } catch (erro) {
    if (DURANTE_O_BUILD) return null;

    throw erro;
  }
}

export default async function Home() {
  const dados = await carregarHome();

  return (
    <main className={styles.pagina}>
      <div className={styles.topo}>
        <section className={styles.abertura}>
          <p className={styles.meta}>EDIÇÃO DE {formatarMesAtual()}</p>
          <h1 className={styles.titulo}>Um blog sobre construir software, uma consulta de cada vez.</h1>
          <p className={styles.linhaFina}>Back, front, DevOps e dados, escritos por Matheus Sales.</p>
        </section>

        {dados && (
          <aside className={styles.temas} aria-label="Temas">
            <TemasDoBlog temas={dados.temas} />
          </aside>
        )}
      </div>

      {!dados && (
        <p className={styles.aviso}>A API está acordando. Os posts aparecem aqui em alguns minutos.</p>
      )}

      {dados && !dados.destaque && <p className={styles.aviso}>Nenhum post publicado ainda.</p>}

      {dados?.destaque && (
        <>
          <section className={styles.secao} aria-label="Edição da semana">
            <CartaoDestaque post={dados.destaque} />
          </section>

          <section className={styles.secao}>
            <h2 className={styles.tituloDaSecao}>Últimos posts</h2>
            <ListaDePosts posts={dados.ultimos} vazio="Os próximos posts aparecem aqui." />
          </section>
        </>
      )}
    </main>
  );
}
