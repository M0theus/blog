import { redirect } from 'next/navigation';
import { lerSessao } from '@/lib/sessao';
import FormularioDeLogin from './FormularioDeLogin';
import estilos from './entrar.module.css';

export const metadata = {
  title: 'Entrar',
  robots: { index: false, follow: false },
};

export default async function PaginaEntrar({ searchParams }) {
  const { de, expirou } = await searchParams;

  if (!expirou && (await lerSessao())) redirect('/painel');

  return (
    <section className={estilos.pagina}>
      <h1 className={estilos.titulo}>Entrar</h1>
      <p className={estilos.linhaFina}>Área de quem escreve no DQL Tech.</p>
      {expirou && (
        <p className={estilos.erro} role="status">
          Sua sessão expirou. Entre de novo.
        </p>
      )}
      <FormularioDeLogin de={typeof de === 'string' ? de : ''} />
    </section>
  );
}
