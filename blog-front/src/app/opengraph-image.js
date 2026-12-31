import { ImageResponse } from 'next/og';
import { Cartao, TAMANHO, opcoesDeFonte } from '@/lib/og/cartao';
import { site } from '@/lib/site';

export const size = TAMANHO;
export const contentType = 'image/png';
export const alt = 'DQL Tech — Um blog sobre construir software';

export default async function ImagemDoSite() {
  const titulo = 'Um blog sobre construir software';
  const sobretitulo = 'BACK-END · FRONT-END · DEVOPS · DADOS';
  const assinatura = `por ${site.autor}`;

  return new ImageResponse(
    <Cartao sobretitulo={sobretitulo} titulo={titulo} assinatura={assinatura} />,
    { ...TAMANHO, fonts: await opcoesDeFonte(titulo, `${sobretitulo}${assinatura}`) },
  );
}
