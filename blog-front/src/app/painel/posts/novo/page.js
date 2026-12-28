import Link from 'next/link';
import { buscarNoPainel } from '@/lib/painel';
import FormularioNovoPost from './FormularioNovoPost';
import estilos from '../editor.module.css';

export const metadata = { title: 'Novo post' };

export default async function PaginaNovoPost() {
  const temas = await buscarNoPainel('/painel/temas');

  return (
    <section className={estilos.formularioEstreito}>
      <Link href="/painel" className={estilos.voltar}>
        ← Voltar para os posts
      </Link>
      <h1 className={estilos.titulo}>Novo post</h1>
      <p className={estilos.linhaFina}>
        O post nasce como <strong className={estilos.rascunho}>rascunho</strong>. Você publica
        depois, na tela de edição.
      </p>
      <FormularioNovoPost temas={temas ?? []} />
    </section>
  );
}
