import { notFound } from 'next/navigation';
import { buscarNoPainel } from '@/lib/painel';
import { salvarPost } from '../../acoes';
import EditorDoPost from './EditorDoPost';

export const metadata = { title: 'Editar post' };

export default async function PaginaEditar({ params }) {
  const { id } = await params;

  if (!/^\d{1,9}$/.test(id)) notFound();

  const [post, temas] = await Promise.all([
    buscarNoPainel(`/painel/posts/${id}`),
    buscarNoPainel('/painel/temas'),
  ]);

  if (!post) notFound();

  return (
    <EditorDoPost postInicial={post} temas={temas ?? []} salvar={salvarPost.bind(null, post.id)} />
  );
}
