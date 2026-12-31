'use client';

import Form from 'next/form';
import Link from 'next/link';
import { usePathname } from 'next/navigation';
import { useEffect, useRef } from 'react';
import styles from './Cabecalho.module.css';

function estaDigitando(elemento) {
  if (!elemento) return false;
  const tag = elemento.tagName;
  return tag === 'INPUT' || tag === 'TEXTAREA' || tag === 'SELECT' || elemento.isContentEditable;
}

export default function BuscaDoCabecalho() {
  const caminho = usePathname();
  const campo = useRef(null);
  const naPaginaDeBusca = caminho === '/busca';

  useEffect(() => {
    if (naPaginaDeBusca) return undefined;

    function aoApertar(evento) {
      if (evento.key !== '/' || evento.ctrlKey || evento.metaKey || evento.altKey || evento.isComposing) return;
      if (estaDigitando(document.activeElement)) return;
      if (!campo.current || campo.current.offsetParent === null) return;

      evento.preventDefault();
      campo.current.focus();
    }

    window.addEventListener('keydown', aoApertar);
    return () => window.removeEventListener('keydown', aoApertar);
  }, [naPaginaDeBusca]);

  if (naPaginaDeBusca) return null;

  return (
    <>
      <Form action="/busca" role="search" className={styles.busca}>
        <label className={styles.campoDeBusca}>
          <svg width="16" height="16" viewBox="0 0 24 24" aria-hidden="true">
            <circle cx="11" cy="11" r="7" stroke="currentColor" strokeWidth="2" fill="none" />
            <path d="M16.5 16.5L21 21" stroke="currentColor" strokeWidth="2" strokeLinecap="round" />
          </svg>
          <span className={styles.somenteLeitor}>Buscar posts</span>
          <input
            ref={campo}
            type="search"
            name="q"
            placeholder="Buscar posts…"
            maxLength={100}
            autoComplete="off"
            className={styles.entradaDeBusca}
          />
          <kbd className={styles.atalho} aria-hidden="true">
            /
          </kbd>
        </label>
      </Form>

      <Link href="/busca" className={styles.lupa} aria-label="Buscar posts">
        <svg width="20" height="20" viewBox="0 0 24 24" aria-hidden="true">
          <circle cx="11" cy="11" r="7" stroke="currentColor" strokeWidth="2" fill="none" />
          <path d="M16.5 16.5L21 21" stroke="currentColor" strokeWidth="2" strokeLinecap="round" />
        </svg>
      </Link>
    </>
  );
}
