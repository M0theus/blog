import Link from 'next/link';
import Logo from './Logo';
import styles from './Cabecalho.module.css';

export default function Cabecalho() {
  return (
    <header className={styles.cabecalho}>
      <div className={styles.conteudo}>
        <Logo />
        <nav className={styles.navegacao} aria-label="Principal">
          <Link href="/arquivo" prefetch={false}>Arquivo</Link>
          <Link href="/sobre" prefetch={false}>Sobre</Link>
        </nav>
      </div>
    </header>
  );
}
