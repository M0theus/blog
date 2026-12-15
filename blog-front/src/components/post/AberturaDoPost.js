import { formatarDataCurta } from '@/lib/datas';
import styles from './AberturaDoPost.module.css';

function iniciais(nome) {
  const palavras = nome.trim().split(/\s+/);
  const primeira = palavras[0]?.[0] ?? '';
  const ultima = palavras.length > 1 ? palavras[palavras.length - 1][0] : '';
  return (primeira + ultima).toUpperCase();
}

export default function AberturaDoPost({ post }) {
  return (
    <header className={styles.abertura}>
      <p className={styles.meta}>
        {post.temaPrincipal && `${post.temaPrincipal.nome.toUpperCase()} · `}
        {post.tempoLeituraMin} MIN ·{' '}
        <time dateTime={post.publicadoEm}>{formatarDataCurta(post.publicadoEm)}</time>
      </p>

      <h1 className={styles.titulo}>{post.titulo}</h1>

      <p className={styles.linhaFina}>{post.linhaFina}</p>

      <div className={styles.autor}>
        <span className={styles.avatar} aria-hidden="true">
          {iniciais(post.autor.nome)}
        </span>
        <span>
          por <strong className={styles.nomeDoAutor}>{post.autor.nome}</strong>
        </span>
      </div>
    </header>
  );
}
