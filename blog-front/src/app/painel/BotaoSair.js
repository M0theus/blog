import { sair } from '../entrar/acoes';
import estilos from './painel.module.css';

export default function BotaoSair() {
  return (
    <form action={sair}>
      <button type="submit" className={estilos.sair}>
        Sair
      </button>
    </form>
  );
}
