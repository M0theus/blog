import styles from './page.module.css';

export default function Home() {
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
    </main>
  );
}
