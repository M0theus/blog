import Link from 'next/link';
import ListaDePosts from '@/components/home/ListaDePosts';
import { palavrasDaBusca } from '@/lib/marcarPalavras';
import { buscarPosts } from '@/services/busca';
import { obterTemas } from '@/services/temas';
import CampoDeBusca from './CampoDeBusca';
import { montarEnderecoDaBusca } from './endereco';
import estilos from './busca.module.css';

export const metadata = {
  title: 'Buscar',
  robots: { index: false, follow: true },
};

function lerTexto(valor, limite) {
  return typeof valor === 'string' ? valor.slice(0, limite).trim() : '';
}

export default async function PaginaBusca({ searchParams }) {
  const parametros = await searchParams;
  const q = lerTexto(parametros.q, 100);
  const tema = lerTexto(parametros.tema, 60);

  const [{ total, posts }, temas] = await Promise.all([buscarPosts({ q, tema }), obterTemas()]);
  const temaAtivo = temas.find((t) => t.slug === tema);

  const resumo = [
    `${total} ${total === 1 ? 'post' : 'posts'}`,
    q && `“${q}”`,
    tema && `tema: ${tema}`,
  ]
    .filter(Boolean)
    .join(' · ');

  return (
    <main className={estilos.pagina}>
      <h1 className={estilos.titulo}>Buscar posts</h1>

      <CampoDeBusca q={q} tema={tema}>
        <div className={estilos.rotuloTemas} id="rotulo-temas">
          Temas
        </div>
        <nav className={estilos.temas} aria-labelledby="rotulo-temas">
          <Link
            href={montarEnderecoDaBusca({ q })}
            className={!tema ? estilos.temaAtivo : estilos.tema}
            aria-current={!tema ? 'true' : undefined}
            scroll={false}
          >
            Todos
          </Link>
          {temas.map((t) => {
            const ativo = t.slug === tema;
            return (
              <Link
                key={t.slug}
                href={montarEnderecoDaBusca({ q, tema: ativo ? undefined : t.slug })}
                className={ativo ? estilos.temaAtivo : estilos.tema}
                aria-current={ativo ? 'true' : undefined}
                scroll={false}
              >
                {t.nome}
                {ativo && <span aria-label="tirar filtro"> ×</span>}
              </Link>
            );
          })}
        </nav>

        <div className={estilos.barraDoResultado}>
          <span role="status" className={estilos.resumo}>
            {resumo}
          </span>
          {(q || tema) && (
            <Link href="/busca" className={estilos.limpar}>
              Limpar filtros
            </Link>
          )}
        </div>

        {total > posts.length && (
          <p className={estilos.aviso}>
            Mostrando {posts.length} de {total}. Escreva mais palavras ou escolha um tema para refinar.
          </p>
        )}

        {posts.length > 0 ? (
          <ListaDePosts posts={posts} palavras={palavrasDaBusca(q)} />
        ) : (
          <div className={estilos.vazio}>
            <svg className={estilos.vazioIcone} width="40" height="40" viewBox="0 0 24 24" aria-hidden="true">
              <circle cx="11" cy="11" r="7" stroke="currentColor" strokeWidth="1.5" fill="none" />
              <path d="M16.5 16.5L21 21" stroke="currentColor" strokeWidth="1.5" strokeLinecap="round" />
            </svg>
            <h2 className={estilos.vazioTitulo}>Nenhum post encontrado</h2>
            <p className={estilos.vazioTexto}>
              Tente outra palavra
              {temaAtivo ? ` ou tire o filtro de ${temaAtivo.nome}` : ''}. A busca procura só nos títulos.
            </p>
            <div className={estilos.vazioBotoes}>
              <Link href="/busca" className={estilos.botaoPrincipal}>
                Limpar filtros
              </Link>
              <Link href="/" className={estilos.botaoSecundario}>
                Ir para a Home
              </Link>
            </div>
          </div>
        )}
      </CampoDeBusca>
    </main>
  );
}
