import { toString } from 'hast-util-to-string';
import BotaoCopiar from './BotaoCopiar';
import styles from './BlocoDeCodigo.module.css';

export default function BlocoDeCodigo({ node, children }) {
  const codigo = node?.children?.find((filho) => filho.tagName === 'code');
  const classes = codigo?.properties?.className ?? [];
  const linguagem = classes.find((classe) => String(classe).startsWith('language-'))?.replace('language-', '');
  const texto = codigo ? toString(codigo).replace(/\n$/, '') : '';

  return (
    <figure className={styles.bloco}>
      <figcaption className={styles.cabecalho}>
        <span>{linguagem ?? 'código'}</span>
        <BotaoCopiar texto={texto} />
      </figcaption>
      <pre className={styles.pre}>{children}</pre>
    </figure>
  );
}
