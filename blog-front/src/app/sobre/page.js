import { site } from '@/lib/site';
import styles from './page.module.css';

export const metadata = {
  title: 'Sobre',
  description:
    'Quem escreve o DQL Tech e como o blog é feito: .NET, Next.js e PostgreSQL, com deploy automático a cada merge.',
};

const ARQUITETURA = [
  { nome: 'Leitor', detalhe: 'navegador' },
  { nome: 'Next.js', detalhe: 'Vercel · cache ISR', destaque: true },
  { nome: 'API .NET', detalhe: 'Render · Docker' },
  { nome: 'PostgreSQL', detalhe: 'Neon' },
];

export default function PaginaSobre() {
  const redes = site.redes.filter((rede) => rede.url);

  return (
    <main className={styles.pagina}>
      <h1 className={styles.titulo}>Sobre</h1>

      <section className={styles.autor} aria-labelledby="quem-escreve">
        <span className={styles.avatar} aria-hidden="true">
          MS
        </span>
        <div>
          <h2 id="quem-escreve" className={styles.nome}>
            {site.autor}
          </h2>
          <p className={styles.papel}>
            Técnico em Redes de Computadores · Estudante de Ciência da Computação
          </p>
          {redes.length > 0 && (
            <ul className={styles.redes}>
              {redes.map((rede) => (
                <li key={rede.nome}>
                  <a href={rede.url} className={styles.rede} target="_blank" rel="noopener noreferrer">
                    {rede.nome}
                  </a>
                </li>
              ))}
            </ul>
          )}
        </div>
      </section>

      <p className={styles.texto}>
        O que me move é olhar para o dia a dia e pensar em como a computação pode deixá-lo mais
        simples. É isso que eu tento construir, e é sobre isso que escrevo aqui: como a tecnologia
        pode resolver um problema de verdade?
      </p>

      <h2 className={styles.subtitulo}>Sobre o blog</h2>
      <p className={styles.texto}>
        O {site.nome} é onde eu escrevo sobre o que estou construindo e aprendendo: back-end,
        front-end, DevOps, dados e computação em geral. O nome vem do <strong>DQL</strong> (Data Query Language), a parte
        do SQL que faz consultas.
      </p>

      <h2 className={styles.subtitulo}>Como o blog é feito</h2>
      <p className={styles.texto}>
        O blog é o próprio projeto de portfólio: código aberto, deploy automático a cada merge e tudo
        em planos gratuitos.
      </p>

      <figure className={styles.diagrama}>
        <ol className={styles.caminho} aria-label="Caminho de uma visita, do leitor ao banco de dados">
          {ARQUITETURA.map((parte) => (
            <li key={parte.nome} className={parte.destaque ? styles.parteDestaque : styles.parte}>
              <span className={styles.nomeDaParte}>{parte.nome}</span>
              <span className={styles.detalheDaParte}>{parte.detalhe}</span>
            </li>
          ))}
        </ol>
        <figcaption className={styles.legenda}>
          GitHub Actions testa cada pull request e publica a API e as migrations a cada merge.
        </figcaption>
      </figure>

      <ul className={styles.destaques}>
        <li>
          <strong>API:</strong> .NET 11 em camadas, EF Core e PostgreSQL
        </li>
        <li>
          <strong>Site:</strong> Next.js com Server Actions e cache que atualiza na hora
        </li>
        <li>
          <strong>Login do painel:</strong> JWT num cookie httpOnly, sem o token passar pelo navegador
        </li>
      </ul>

      <p className={styles.texto}>
        <a href={site.repositorio} className={styles.linkDoCodigo} target="_blank" rel="noopener noreferrer">
          Ver o código no GitHub →
        </a>
      </p>
    </main>
  );
}
