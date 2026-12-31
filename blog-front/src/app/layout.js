import { Fraunces, IBM_Plex_Sans, IBM_Plex_Mono } from 'next/font/google';
import Cabecalho from '@/components/layout/Cabecalho';
import Rodape from '@/components/layout/Rodape';
import { site } from '@/lib/site';
import './globals.css';
import styles from './layout.module.css';

const fraunces = Fraunces({
  subsets: ['latin'],
  weight: ['400', '700'],
  style: ['normal', 'italic'],
  variable: '--fonte-titulo',
});

const plexSans = IBM_Plex_Sans({
  subsets: ['latin'],
  weight: ['400', '500'],
  variable: '--fonte-texto',
});

const plexMono = IBM_Plex_Mono({
  subsets: ['latin'],
  weight: ['400', '500'],
  variable: '--fonte-codigo',
});

const descricao = 'Um blog sobre construir software, uma consulta de cada vez.';

export const metadata = {
  metadataBase: new URL(site.url),
  title: {
    default: `${site.nome} — Um blog sobre construir software`,
    template: `%s · ${site.nome}`,
  },
  description: descricao,
  openGraph: {
    type: 'website',
    locale: 'pt_BR',
    siteName: site.nome,
    title: site.nome,
    description: descricao,
  },
  twitter: {
    card: 'summary_large_image',
    title: site.nome,
    description: descricao,
  },
};

const scriptDoTema = `(function () {
  try {
    var tema = localStorage.getItem('tema');
    if (tema === 'claro' || tema === 'escuro') {
      document.documentElement.dataset.tema = tema;
    }
  } catch (e) {}
})();`;

export default function RootLayout({ children }) {
  return (
    <html
      lang="pt-BR"
      className={`${fraunces.variable} ${plexSans.variable} ${plexMono.variable}`}
      suppressHydrationWarning
    >
      <head>
        <script dangerouslySetInnerHTML={{ __html: scriptDoTema }} />
      </head>
      <body>
        <div className={styles.site}>
          <Cabecalho />
          <div className={styles.conteudo}>{children}</div>
          <Rodape />
        </div>
      </body>
    </html>
  );
}
