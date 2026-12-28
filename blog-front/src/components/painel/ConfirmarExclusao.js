'use client';

import { useEffect, useRef } from 'react';
import estilos from './ConfirmarExclusao.module.css';

export default function ConfirmarExclusao({ post, pendente, erro, aoConfirmar, aoCancelar }) {
  const dialogo = useRef(null);

  useEffect(() => {
    dialogo.current?.showModal();
  }, []);

  return (
    <dialog
      ref={dialogo}
      className={estilos.dialogo}
      aria-labelledby="titulo-exclusao"
      onClose={aoCancelar}
    >
      <h2 id="titulo-exclusao" className={estilos.titulo}>
        Excluir este post?
      </h2>

      <div className={estilos.post}>
        <strong>{post.titulo}</strong>
        <span className={post.status === 'Publicado' ? estilos.publicado : estilos.rascunho}>
          {post.status}
        </span>
      </div>

      <p className={estilos.texto}>
        O texto e as leituras deste post são apagados de vez.{' '}
        <strong className={estilos.alerta}>Não dá para desfazer.</strong>
      </p>

      {post.status === 'Publicado' && (
        <p className={estilos.dica}>
          Prefere só tirar do ar? Use “Despublicar”: o post volta a ser rascunho.
        </p>
      )}

      {erro && (
        <p className={estilos.alerta} role="alert">
          {erro}
        </p>
      )}

      <div className={estilos.botoes}>
        <button type="button" className={estilos.cancelar} onClick={aoCancelar} autoFocus>
          Cancelar
        </button>
        <button type="button" className={estilos.excluir} onClick={aoConfirmar} disabled={pendente}>
          {pendente ? 'Excluindo…' : 'Excluir de vez'}
        </button>
      </div>
    </dialog>
  );
}
