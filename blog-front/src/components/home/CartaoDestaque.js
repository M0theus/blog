import Link from 'next/link';
import styles from './CartaoDestaque.module.css';

export default function CartaoDestaque({ post }) {
  return (
    <Link href={`/posts/${post.slug}`} className={styles.cartao}>
      <span className={styles.meta}>
        EDIÇÃO DA SEMANA · {post.temaPrincipal && `${post.temaPrincipal.nome.toUpperCase()} · `}
        {post.tempoLeituraMin} MIN
      </span>
      <span className={styles.titulo}>{post.titulo}</span>
      <span className={styles.linhaFina}>{post.linhaFina}</span>
      <span className={styles.chamada}>Ler o post →</span>
    </Link>
  );
}
