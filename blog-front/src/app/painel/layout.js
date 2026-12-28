import { redirect } from 'next/navigation';
import { lerSessao } from '@/lib/sessao';
import { site } from '@/lib/site';
import BotaoSair from './BotaoSair';
import estilos from './painel.module.css';

export const metadata = {
  title: { default: 'Painel', template: `%s · ${site.nome}` },
  robots: { index: false, follow: false },
};

export default async function LayoutDoPainel({ children }) {
  const sessao = await lerSessao();
  if (!sessao) redirect('/entrar?de=/painel');

  return (
    <div className={estilos.painel}>
      <div className={estilos.barra}>
        <span>
          Olá, <strong>{sessao.nome}</strong>
          <span className={estilos.papel}>{sessao.papel}</span>
        </span>
        <BotaoSair />
      </div>
      {children}
    </div>
  );
}
