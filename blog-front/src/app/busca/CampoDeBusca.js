'use client';

import Form from 'next/form';
import { useRouter } from 'next/navigation';
import { useEffect, useRef, useState, useTransition } from 'react';
import { montarEnderecoDaBusca } from './endereco';
import estilos from './busca.module.css';

const ESPERA_AO_DIGITAR = 350;

export default function CampoDeBusca({ q, tema, children }) {
  const router = useRouter();
  const [buscando, iniciar] = useTransition();
  const [temTexto, setTemTexto] = useState(Boolean(q));
  const espera = useRef(null);
  const campo = useRef(null);
  const ultimoEnviado = useRef(q);

  useEffect(() => () => clearTimeout(espera.current), []);

  useEffect(() => {
    if (q === ultimoEnviado.current) return;
    ultimoEnviado.current = q;
    clearTimeout(espera.current);
    if (campo.current && campo.current.value !== q) {
      campo.current.value = q;
      setTemTexto(Boolean(q));
    }
  }, [q]);

  function buscar(texto) {
    ultimoEnviado.current = texto.trim();
    iniciar(() => {
      router.replace(montarEnderecoDaBusca({ q: texto, tema }), { scroll: false });
    });
  }

  function aoDigitar(evento) {
    const texto = evento.target.value;
    setTemTexto(texto.length > 0);
    clearTimeout(espera.current);
    espera.current = setTimeout(() => buscar(texto), ESPERA_AO_DIGITAR);
  }

  function aoEnviar() {
    clearTimeout(espera.current);
  }

  function limpar() {
    clearTimeout(espera.current);
    campo.current.value = '';
    setTemTexto(false);
    campo.current.focus();
    buscar('');
  }

  return (
    <>
      <Form action="/busca" className={estilos.formulario} role="search" onSubmit={aoEnviar}>
        <label className={estilos.campo}>
          <svg width="22" height="22" viewBox="0 0 24 24" aria-hidden="true">
            <circle cx="11" cy="11" r="7" stroke="currentColor" strokeWidth="2" fill="none" />
            <path d="M16.5 16.5L21 21" stroke="currentColor" strokeWidth="2" strokeLinecap="round" />
          </svg>
          <span className={estilos.somenteLeitor}>Buscar pelo título</span>
          <input
            ref={campo}
            type="search"
            name="q"
            defaultValue={q}
            onChange={aoDigitar}
            placeholder="Buscar pelo título…"
            maxLength={100}
            autoComplete="off"
            className={estilos.entrada}
          />
          {tema && <input type="hidden" name="tema" value={tema} />}
          {temTexto && (
            <button type="button" className={estilos.limparCampo} onClick={limpar} aria-label="Limpar busca">
              ×
            </button>
          )}
        </label>
      </Form>

      <div className={estilos.resultados} data-buscando={buscando} aria-busy={buscando}>
        {children}
      </div>
    </>
  );
}
