import Form from 'next/form';
import Link from 'next/link';
import { obterPostsRecentes } from '@/services/posts';
import styles from './erros.module.css';

export const metadata = {
  title: 'Página não encontrada',
};

async function carregarRecentes() {
  try {
    return await obterPostsRecentes(3);
  } catch {
    return [];
  }
}

export default async function NaoEncontrada() {
  const recentes = await carregarRecentes();

  return (
    <main className={styles.pagina}>
      <p className={styles.codigo}>
        404 · <span className={styles.destaque}>0 linhas retornadas</span>
      </p>
      <h1 className={styles.titulo}>Esta página não existe</h1>
      <p className={styles.texto}>
        O endereço pode estar errado, ou o post saiu do ar. Tente buscar pelo título:
      </p>

      <Form action="/busca" role="search" className={styles.busca}>
        <label className={styles.campo}>
          <svg width="20" height="20" viewBox="0 0 24 24" aria-hidden="true">
            <circle cx="11" cy="11" r="7" stroke="currentColor" strokeWidth="2" fill="none" />
            <path d="M16.5 16.5L21 21" stroke="currentColor" strokeWidth="2" strokeLinecap="round" />
          </svg>
          <span className={styles.somenteLeitor}>Buscar posts</span>
          <input
            type="search"
            name="q"
            placeholder="Buscar posts…"
            maxLength={100}
            autoComplete="off"
            className={styles.entrada}
          />
        </label>
      </Form>

      {recentes.length > 0 && (
        <>
          <p className={styles.rotulo}>OU LEIA UM DOS MAIS RECENTES</p>
          <ul className={styles.recentes}>
            {recentes.map((post) => (
              <li key={post.slug}>
                <Link href={`/posts/${post.slug}`} className={styles.post}>
                  {post.titulo}
                </Link>
              </li>
            ))}
          </ul>
        </>
      )}

      <Link href="/" className={styles.botaoPrincipal}>
        Ir para a Home
      </Link>
    </main>
  );
}
