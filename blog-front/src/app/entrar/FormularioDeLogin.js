'use client';

import { useActionState } from 'react';
import { entrar } from './acoes';
import estilos from './entrar.module.css';

export default function FormularioDeLogin({ de }) {
  const [estado, acao, enviando] = useActionState(entrar, { erro: null, email: '' });

  return (
    <form action={acao} className={estilos.formulario} noValidate>
      <input type="hidden" name="de" value={de ?? ''} />

      <label className={estilos.campo}>
        <span>E-mail</span>
        <input
          type="email"
          name="email"
          autoComplete="username"
          defaultValue={estado.email}
          required
        />
      </label>

      <label className={estilos.campo}>
        <span>Senha</span>
        <input type="password" name="senha" autoComplete="current-password" required />
      </label>

      {estado.erro && (
        <p className={estilos.erro} role="alert">
          {estado.erro}
        </p>
      )}

      <button type="submit" className={estilos.botao} disabled={enviando}>
        {enviando ? 'Entrando…' : 'Entrar'}
      </button>
    </form>
  );
}
