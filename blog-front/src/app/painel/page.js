import Link from 'next/link';
import TabelaDePosts from '@/components/painel/TabelaDePosts';
import { buscarNoPainel } from '@/lib/painel';
import { lerSessao } from '@/lib/sessao';
import estilos from './painel.module.css';

const FILTROS = [
  { valor: undefined, rotulo: 'Todos' },
  { valor: 'Publicado', rotulo: 'Publicados' },
  { valor: 'Rascunho', rotulo: 'Rascunhos' },
];

function plural(quantidade, um, varios) {
  return `${quantidade} ${quantidade === 1 ? um : varios}`;
}

export default async function PaginaDoPainel({ searchParams }) {
  const [sessao, todos, { status }] = await Promise.all([
    lerSessao(),
    buscarNoPainel('/painel/posts'),
    searchParams,
  ]);

  const filtroAtivo = FILTROS.find((f) => f.valor === status)?.valor;
  const posts = filtroAtivo ? todos.filter((p) => p.status === filtroAtivo) : todos;
  const contar = (valor) => (valor ? todos.filter((p) => p.status === valor).length : todos.length);

  const mostrarAutor = sessao?.papel === 'Admin';

  return (
    <section>
      <div className={estilos.topo}>
        <div>
          <h1 className={estilos.titulo}>Posts</h1>
          <p className={estilos.vazio}>
            {plural(contar(undefined), 'post', 'posts')} ·{' '}
            {plural(contar('Publicado'), 'publicado', 'publicados')} ·{' '}
            {plural(contar('Rascunho'), 'rascunho', 'rascunhos')}
          </p>
        </div>
        <Link href="/painel/posts/novo" className={estilos.novoPost}>
          + Novo post
        </Link>
      </div>

      <nav className={estilos.filtros} aria-label="Filtrar por status">
        {FILTROS.map((filtro) => (
          <Link
            key={filtro.rotulo}
            href={filtro.valor ? `/painel?status=${filtro.valor}` : '/painel'}
            className={filtro.valor === filtroAtivo ? estilos.filtroAtivo : estilos.filtro}
            aria-current={filtro.valor === filtroAtivo ? 'page' : undefined}
          >
            {filtro.rotulo} · {contar(filtro.valor)}
          </Link>
        ))}
      </nav>

      <TabelaDePosts posts={posts} mostrarAutor={mostrarAutor} ehAdmin={mostrarAutor} />
    </section>
  );
}
