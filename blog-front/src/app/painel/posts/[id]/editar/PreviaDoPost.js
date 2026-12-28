import AberturaDoPost from '@/components/post/AberturaDoPost';
import ConteudoDoPost from '@/components/post/ConteudoDoPost';
import estilos from '../../editor.module.css';

export default function PreviaDoPost({ campos, tema, autor, publicadoEm, minutos }) {
  const post = {
    titulo: campos.titulo || 'Sem título',
    linhaFina: campos.linhaFina,
    temaPrincipal: tema ? { nome: tema.nome } : null,
    tempoLeituraMin: minutos,
    publicadoEm: publicadoEm ?? new Date().toISOString(),
    autor: { nome: autor },
  };

  return (
    <article className={estilos.previa}>
      <AberturaDoPost post={post} />
      <ConteudoDoPost markdown={campos.conteudo} />
    </article>
  );
}
