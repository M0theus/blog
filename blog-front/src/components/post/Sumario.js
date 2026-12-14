'use client';

import { useEffect, useState } from 'react';
import styles from './Sumario.module.css';

export default function Sumario({ titulos }) {
  const [ativo, setAtivo] = useState(titulos[0].id);

  useEffect(() => {
    function atualizar() {
      const fimDaPagina = window.innerHeight + window.scrollY >= document.documentElement.scrollHeight - 2;
      const limite = window.innerHeight * 0.3;

      const lidos = titulos.filter(({ id }) => {
        const elemento = document.getElementById(id);
        return elemento && elemento.getBoundingClientRect().top <= limite;
      });

      const atual = fimDaPagina && window.scrollY > 0 ? titulos.at(-1) : (lidos.at(-1) ?? titulos[0]);
      setAtivo(atual.id);
    }

    const quadro = requestAnimationFrame(atualizar);
    window.addEventListener('scroll', atualizar, { passive: true });

    return () => {
      cancelAnimationFrame(quadro);
      window.removeEventListener('scroll', atualizar);
    };
  }, [titulos]);

  const lista = (
    <ul className={styles.lista}>
      {titulos.map((titulo) => (
        <li key={titulo.id} className={titulo.nivel === 3 ? styles.subitem : undefined}>
          <a
            href={`#${titulo.id}`}
            className={titulo.id === ativo ? styles.ativo : undefined}
            aria-current={titulo.id === ativo ? 'location' : undefined}
          >
            {titulo.texto}
          </a>
        </li>
      ))}
    </ul>
  );

  return (
    <>
      <details className={styles.celular}>
        <summary className={styles.rotulo}>
          NESTE POST · {titulos.length} {titulos.length === 1 ? 'SEÇÃO' : 'SEÇÕES'}
        </summary>
        {lista}
      </details>

      <nav className={styles.desktop} aria-label="Neste post">
        <p className={styles.rotulo}>NESTE POST</p>
        {lista}
      </nav>
    </>
  );
}
