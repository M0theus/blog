import styles from './TemasDoBlog.module.css';

export default function TemasDoBlog({ temas }) {
  if (temas.length === 0) return null;

  return (
    <>
      <div className={styles.faixa}>
        <span className={styles.rotulo}>TEMAS</span>
        {temas.map((tema) => (
          <span key={tema.slug} className={styles.pilula}>
            {tema.slug}
            <span className={styles.numero}>{tema.posts}</span>
          </span>
        ))}
      </div>

      <div className={styles.tabela}>
        <p className={styles.consulta}>
          <span className={styles.palavraChave}>SELECT</span> tema, <span className={styles.palavraChave}>COUNT</span>(*)
          <br />
          <span className={styles.palavraChave}>FROM</span> posts <span className={styles.palavraChave}>GROUP BY</span> tema;
        </p>

        <table className={styles.resultado}>
          <thead>
            <tr>
              <th scope="col">tema</th>
              <th scope="col" className={styles.direita}>posts</th>
            </tr>
          </thead>
          <tbody>
            {temas.map((tema) => (
              <tr key={tema.slug}>
                <th scope="row">{tema.slug}</th>
                <td className={styles.direita}>{tema.posts}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </>
  );
}
