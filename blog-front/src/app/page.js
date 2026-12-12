import styles from './page.module.css';

export const revalidate = 300;

async function consultarStatus() {
  const inicio = Date.now();

  try {
    const resposta = await fetch(`${process.env.API_URL}/health`, {
      signal: AbortSignal.timeout(10000),
      next: { revalidate: 300 },
    });
    const texto = await resposta.text();

    return { noAr: resposta.ok && texto === 'Healthy', ms: Date.now() - inicio };
  } catch {
    return { noAr: false, ms: Date.now() - inicio };
  }
}

function emSegundos(ms) {
  return (ms / 1000).toFixed(3).replace('.', ',');
}

export default async function Home() {
  const status = await consultarStatus();

  return (
    <main className={styles.pagina}>
      <p className={styles.logo}>
        DQL<span className={styles.pontoEVirgula}>;</span> Tech
      </p>

      <p className={styles.meta}>EDIÇÃO 000 · EM CONSTRUÇÃO</p>

      <h1 className={styles.titulo}>Um blog sobre construir software, uma consulta de cada vez.</h1>

      <p className={styles.linhaFina}>
        Back, front, DevOps e dados, escritos por Matheus Sales. Os primeiros posts estão a caminho.
      </p>

      <p className={styles.consulta}>
        <span className={styles.palavraChave}>SELECT</span> * <span className={styles.palavraChave}>FROM</span> posts;
      </p>
      <p className={styles.resultado}>→ 0 linhas retornadas. Por enquanto.</p>

      <p className={styles.consulta}>
        <span className={styles.palavraChave}>SELECT</span> status <span className={styles.palavraChave}>FROM</span> api;
      </p>
      <p className={styles.resultado}>
        {status.noAr
          ? `→ 1 linha retornada em ${emSegundos(status.ms)}s: API e banco no ar.`
          : '→ A API está dormindo. Ela acorda em até um minuto; volte daqui a pouco.'}
      </p>
    </main>
  );
}