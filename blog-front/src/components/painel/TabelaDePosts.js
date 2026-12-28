import Link from 'next/link';
import { formatarDataCurta } from '@/lib/datas';
import estilos from './TabelaDePosts.module.css';

export default function TabelaDePosts({ posts, mostrarAutor }) {
  if (posts.length === 0) {
    return <p className={estilos.vazio}>Nenhum post aqui.</p>;
  }

  return (
    <div className={estilos.rolagem}>
      <table className={estilos.tabela}>
        <thead>
          <tr>
            <th scope="col">Título</th>
            <th scope="col">Status</th>
            {mostrarAutor && <th scope="col">Autor</th>}
            <th scope="col">Atualizado</th>
          </tr>
        </thead>
        <tbody>
          {posts.map((post) => (
            <tr key={post.id}>
              <td>
                <Link href={`/painel/posts/${post.id}/editar`} className={estilos.tituloDoPost}>
                  {post.titulo}
                </Link>
                {post.destaque && <span className={estilos.destaque}>★ destaque</span>}
                <div className={estilos.slug}>
                  /posts/{post.slug}
                  {post.status === 'Publicado' && (
                    <>
                      {' · '}
                      <Link href={`/posts/${post.slug}`} target="_blank">
                        ver no site
                      </Link>
                    </>
                  )}
                </div>
              </td>
              <td>
                <span
                  className={post.status === 'Publicado' ? estilos.publicado : estilos.rascunho}
                >
                  {post.status}
                </span>
              </td>
              {mostrarAutor && <td>{post.autor}</td>}
              <td className={estilos.data}>{formatarDataCurta(post.atualizadoEm)}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
