import Link from 'next/link';
import ListaDePosts from '@/components/home/ListaDePosts';
import { DURANTE_O_BUILD } from '@/lib/api';
import { obterArquivo } from '@/services/arquivo';
import styles from './page.module.css';

export const revalidate = 300;

export const metadata = {
  title: 'Arquivo',
  description: 'Todos os posts do DQL Tech, organizados por ano.',
};

async function carregarArquivo() {
  try {
    return await obterArquivo();
  } catch (erro) {
    if (DURANTE_O_BUILD) return null;

    throw erro;
  }
}

function resumo(arquivo) {
  if (!arquivo) return 'A API está acordando. Os posts aparecem aqui em alguns minutos';
  const { total, anos } = arquivo;
  if (total === 0) return 'Nenhum post publicado ainda';
  const primeiroAno = anos[anos.length - 1].ano;
  return `${total} ${total === 1 ? 'post' : 'posts'} desde ${primeiroAno}`;
}

export default async function PaginaArquivo() {
  const arquivo = await carregarArquivo();

  return (
    <main className={styles.pagina}>
      <h1 className={styles.titulo}>Arquivo</h1>
      <p className={styles.resumo}>
        {resumo(arquivo)} ·{' '}
        <Link href="/busca" className={styles.buscar}>
          Procurando algo? Buscar posts
        </Link>
      </p>

      {arquivo?.anos.length > 0 && (
        <div className={styles.corpo}>
          <nav className={styles.indice} aria-label="Anos">
            <p className={styles.rotuloIndice}>ANOS</p>
            <ul className={styles.listaDeAnos}>
              {arquivo.anos.map(({ ano, total }) => (
                <li key={ano}>
                  <a href={`#ano-${ano}`} className={styles.linkDoAno}>
                    {ano} <span className={styles.contagem}>{total}</span>
                  </a>
                </li>
              ))}
            </ul>
          </nav>

          <div className={styles.anos}>
            {arquivo.anos.map(({ ano, total, posts }) => (
              <section key={ano} id={`ano-${ano}`} className={styles.ano} aria-labelledby={`titulo-${ano}`}>
                <div className={styles.cabecalhoDoAno}>
                  <h2 id={`titulo-${ano}`} className={styles.numeroDoAno}>
                    {ano}
                  </h2>
                  <span className={styles.contagemDoAno}>
                    {total} {total === 1 ? 'post' : 'posts'}
                  </span>
                </div>
                <ListaDePosts posts={posts} />
              </section>
            ))}
          </div>
        </div>
      )}
    </main>
  );
}
