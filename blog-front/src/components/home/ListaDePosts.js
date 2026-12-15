import Link from 'next/link';
import { formatarDataCurta } from '@/lib/datas';
import styles from './ListaDePosts.module.css';

export default function ListaDePosts({ posts, vazio }) {
  if (posts.length === 0) {
    return <p className={styles.vazio}>{vazio}</p>;
  }

  return (
    <ul className={styles.lista}>
      {posts.map((post) => (
        <li key={post.slug} className={styles.item}>
          <time className={styles.data} dateTime={post.publicadoEm}>
            {formatarDataCurta(post.publicadoEm)}
          </time>

          <div className={styles.texto}>
            <Link href={`/posts/${post.slug}`} className={styles.titulo}>
              {post.titulo}
            </Link>
            <p className={styles.linhaFina}>{post.linhaFina}</p>
          </div>

          {post.temaPrincipal && <span className={styles.tema}>#{post.temaPrincipal.slug}</span>}
        </li>
      ))}
    </ul>
  );
}
