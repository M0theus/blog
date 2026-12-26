import { redirect } from 'next/navigation';
import { lerSessao } from '@/lib/sessao';
import FormularioDeLogin from './FormularioDeLogin';
import estilos from './entrar.module.css';

export const metadata = {
  title: 'Entrar',
  robots: { index: false, follow: false },
};

export default async function PaginaEntrar({ searchParams }) {
  if (await lerSessao()) redirect('/painel');

  const { de } = await searchParams;

  return (
    <section className={estilos.pagina}>
      <h1 className={estilos.titulo}>Entrar</h1>
      <p className={estilos.linhaFina}>Área de quem escreve no DQL Tech.</p>
      <FormularioDeLogin de={typeof de === 'string' ? de : ''} />
    </section>
  );
}
