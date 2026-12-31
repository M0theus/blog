'use client';

import Link from 'next/link';
import { useEffect } from 'react';
import styles from './erros.module.css';

export default function ErroGeral({ error, retry }) {
  useEffect(() => {
    console.error(error);
  }, [error]);

  return (
    <main className={styles.pagina}>
      <p className={`${styles.codigo} ${styles.codigoErro}`}>ERRO · a consulta não terminou</p>
      <h1 className={styles.titulo}>Algo deu errado do nosso lado</h1>
      <p className={styles.texto}>
        O servidor pode estar acordando, o que leva alguns segundos no plano gratuito. Tente de novo em
        instantes.
      </p>

      <div className={styles.botoes}>
        <button type="button" className={styles.botaoPrincipal} onClick={() => retry()}>
          Tentar de novo
        </button>
        <Link href="/" className={styles.botaoSecundario}>
          Ir para a Home
        </Link>
      </div>
    </main>
  );
}
