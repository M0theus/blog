import Link from 'next/link';
import TabelaDePosts from '@/components/painel/TabelaDePosts';
import { buscarNoPainel } from '@/lib/painel';
import { lerSessao } from '@/lib/sessao';
import estilos from './painel.module.css';

export default async function PaginaDoPainel({ searchParams }) {
  const [sessao, posts, { criado }] = await Promise.all([
    lerSessao(),
    buscarNoPainel('/painel/posts'),
    searchParams,
  ]);

  const mostrarAutor = sessao?.papel === 'Admin';

  return (
    <section>
      {typeof criado === 'string' && (
        <p className={estilos.aviso} role="status">
          Rascunho criado: <code>/posts/{criado}</code>
        </p>
      )}

      <div className={estilos.topo}>
        <div>
          <h1 className={estilos.titulo}>Posts</h1>
          <p className={estilos.vazio}>
            {posts.length} {posts.length === 1 ? 'post' : 'posts'}
          </p>
        </div>
        <Link href="/painel/posts/novo" className={estilos.novoPost}>
          + Novo post
        </Link>
      </div>

      <TabelaDePosts posts={posts} mostrarAutor={mostrarAutor} />
    </section>
  );
}
