import Logo from './Logo';
import { site } from '@/lib/site';
import styles from './Rodape.module.css';

export default function Rodape() {
  const redes = site.redes.filter((rede) => rede.url);

  return (
    <footer className={styles.rodape}>
      <div className={styles.conteudo}>
        <Logo tamanho={18} />
        <span>Escrito e mantido por {site.autor} · {new Date().getFullYear()}</span>
        {redes.length > 0 && (
          <span className={styles.redes}>
            {redes.map((rede) => (
              <a key={rede.nome} href={rede.url} target="_blank" rel="noreferrer">
                {rede.nome}
              </a>
            ))}
          </span>
        )}
      </div>
    </footer>
  );
}
