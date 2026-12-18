import FormularioDeLogin from './FormularioDeLogin';
import estilos from './entrar.module.css';

export const metadata = {
  title: 'Entrar',
  robots: { index: false, follow: false },
};

export default function PaginaEntrar() {
  return (
    <section className={estilos.pagina}>
      <h1 className={estilos.titulo}>Entrar</h1>
      <p className={estilos.linhaFina}>Área de quem escreve no DQL Tech.</p>
      <FormularioDeLogin />
    </section>
  );
}
