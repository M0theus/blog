'use client';

import Link from 'next/link';
import { useRouter } from 'next/navigation';
import { useState, useTransition } from 'react';
import {
  despublicarPost,
  destacarPost,
  excluirPost,
  publicarPost,
} from '@/app/painel/posts/acoes';
import ConfirmarExclusao from './ConfirmarExclusao';
import estilos from './TabelaDePosts.module.css';

export default function AcoesDoPost({ post, ehAdmin }) {
  const router = useRouter();
  const [pendente, iniciar] = useTransition();
  const [erro, setErro] = useState(null);
  const [excluindo, setExcluindo] = useState(false);

  function executar(acao) {
    setErro(null);
    iniciar(async () => {
      const resultado = await acao(post.id);
      if (resultado?.erro) setErro(resultado.erro);
      else router.refresh();
    });
  }

  const publicado = post.status === 'Publicado';

  return (
    <div className={estilos.acoes}>
      <Link href={`/painel/posts/${post.id}/editar`} className={estilos.acao}>
        Editar
      </Link>

      {publicado ? (
        <>
          {ehAdmin && !post.destaque && (
            <button type="button" className={estilos.acaoDestacar} disabled={pendente} onClick={() => executar(destacarPost)}>
              Destacar
            </button>
          )}
          <button type="button" className={estilos.acaoNeutra} disabled={pendente} onClick={() => executar(despublicarPost)}>
            Despublicar
          </button>
        </>
      ) : (
        <button type="button" className={estilos.acaoPublicar} disabled={pendente} onClick={() => executar(publicarPost)}>
          Publicar
        </button>
      )}

      <button type="button" className={estilos.acaoExcluir} disabled={pendente} onClick={() => setExcluindo(true)}>
        Excluir
      </button>

      {erro && !excluindo && (
        <span className={estilos.erroDaAcao} role="alert">
          {erro}
        </span>
      )}

      {excluindo && (
        <ConfirmarExclusao
          post={post}
          pendente={pendente}
          erro={erro}
          aoCancelar={() => {
            setExcluindo(false);
            setErro(null);
          }}
          aoConfirmar={() => executar(excluirPost)}
        />
      )}
    </div>
  );
}
