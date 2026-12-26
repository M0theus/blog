import estilos from './painel.module.css';

export default function PaginaDoPainel() {
  return (
    <section>
      <h1 className={estilos.titulo}>Painel</h1>
      <p className={estilos.vazio}>A lista de posts chega na próxima task.</p>
    </section>
  );
}
