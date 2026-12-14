import Link from 'next/link';
import styles from './Logo.module.css';

export default function Logo({ tamanho = 24 }) {
  return (
    <Link href="/" className={styles.logo} style={{ fontSize: tamanho }}>
      DQL<span className={styles.pontoEVirgula}>;</span> Tech
    </Link>
  );
}
