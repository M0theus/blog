'use client';

import estilos from './painel.module.css';

export default function ErroDoPainel({ retry }) {
  return (
    <section>
      <h1 className={estilos.titulo}>Não foi possível carregar o painel</h1>
      <p className={estilos.vazio}>A API pode estar acordando. Espere alguns segundos.</p>
      <button type="button" className={estilos.sair} onClick={() => retry()}>
        Tentar de novo
      </button>
    </section>
  );
}
