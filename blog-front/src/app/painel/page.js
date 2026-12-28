import TabelaDePosts from '@/components/painel/TabelaDePosts';
import { buscarNoPainel } from '@/lib/painel';
import { lerSessao } from '@/lib/sessao';
import estilos from './painel.module.css';

export default async function PaginaDoPainel() {
  const [sessao, posts] = await Promise.all([lerSessao(), buscarNoPainel('/painel/posts')]);

  const mostrarAutor = sessao?.papel === 'Admin';

  return (
    <section>
      <h1 className={estilos.titulo}>Posts</h1>
      <p className={estilos.vazio}>
        {posts.length} {posts.length === 1 ? 'post' : 'posts'}
      </p>
      <TabelaDePosts posts={posts} mostrarAutor={mostrarAutor} />
    </section>
  );
}
