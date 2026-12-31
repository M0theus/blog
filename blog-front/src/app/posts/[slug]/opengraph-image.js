import { ImageResponse } from 'next/og';
import { Cartao, TAMANHO, opcoesDeFonte } from '@/lib/og/cartao';
import { obterPostPorSlug } from '@/services/posts';

export const size = TAMANHO;
export const contentType = 'image/png';
export const alt = 'Cartão com o título do post, o tema e o logo do DQL Tech';

export default async function ImagemDoPost({ params }) {
  const { slug } = await params;
  const post = await obterPostPorSlug(slug);

  const titulo = post?.titulo ?? 'Um blog sobre construir software';
  const sobretitulo = post
    ? [post.temaPrincipal?.nome.toUpperCase(), `${post.tempoLeituraMin} MIN`].filter(Boolean).join(' · ')
    : 'DQL TECH';
  const assinatura = post ? `por ${post.autor.nome}` : '';

  return new ImageResponse(
    <Cartao sobretitulo={sobretitulo} titulo={titulo} assinatura={assinatura} />,
    { ...TAMANHO, fonts: await opcoesDeFonte(titulo, `${sobretitulo}${assinatura}`) },
  );
}
