'use client';

import Link from 'next/link';
import { useActionState, useState } from 'react';
import { criarPost } from '../acoes';
import estilos from '../editor.module.css';

const ESTADO_INICIAL = {
  campos: { titulo: '', linhaFina: '', temaPrincipalId: 0, conteudo: '' },
  erros: {},
  erroGeral: null,
};

function contarPalavras(texto) {
  return texto.split(/\s+/).filter(Boolean).length;
}

export default function FormularioNovoPost({ temas }) {
  const [estado, acao, enviando] = useActionState(criarPost, ESTADO_INICIAL);
  const [palavras, setPalavras] = useState(() => contarPalavras(estado.campos.conteudo));
  const { campos, erros } = estado;

  return (
    <form action={acao} className={estilos.formulario} key={JSON.stringify(campos)} noValidate>
      <Campo rotulo="Título" obrigatorio erro={erros.titulo}>
        <input
          type="text"
          name="titulo"
          defaultValue={campos.titulo}
          placeholder="Ex.: Docker do zero"
          maxLength={200}
          aria-invalid={Boolean(erros.titulo)}
          className={`${estilos.entrada} ${estilos.entradaTitulo}`}
        />
      </Campo>

      <Campo
        rotulo="Linha fina"
        opcional
        erro={erros.linhaFina}
        ajuda="Aparece embaixo do título e nos cartões da Home. Até 300 caracteres."
      >
        <input
          type="text"
          name="linhaFina"
          defaultValue={campos.linhaFina}
          maxLength={300}
          aria-invalid={Boolean(erros.linhaFina)}
          className={estilos.entrada}
        />
      </Campo>

      <Campo rotulo="Tema principal" obrigatorio erro={erros.temaPrincipalId} estreito>
        <select
          name="temaPrincipalId"
          defaultValue={campos.temaPrincipalId || ''}
          aria-invalid={Boolean(erros.temaPrincipalId)}
          className={estilos.entrada}
        >
          <option value="" disabled>
            Escolha um tema
          </option>
          {temas.map((tema) => (
            <option key={tema.id} value={tema.id}>
              {tema.nome}
            </option>
          ))}
        </select>
      </Campo>

      <Campo
        rotulo="Texto em markdown"
        obrigatorio
        erro={erros.conteudo}
        extra={`${palavras} palavras · ~${Math.max(1, Math.round(palavras / 200))} min`}
      >
        <textarea
          name="conteudo"
          rows={14}
          defaultValue={campos.conteudo}
          onChange={(e) => setPalavras(contarPalavras(e.target.value))}
          aria-invalid={Boolean(erros.conteudo)}
          className={`${estilos.entrada} ${estilos.markdown}`}
        />
      </Campo>

      {estado.erroGeral && (
        <p className={estilos.erroGeral} role="alert">
          {estado.erroGeral}
        </p>
      )}

      <div className={estilos.rodapeDoFormulario}>
        <button type="submit" className={estilos.botaoPrincipal} disabled={enviando}>
          {enviando ? 'Criando…' : 'Criar rascunho'}
        </button>
        <Link href="/painel" className={estilos.cancelar}>
          Cancelar
        </Link>
        <span className={estilos.dica}>O endereço (slug) é gerado a partir do título.</span>
      </div>
    </form>
  );
}

function Campo({ rotulo, obrigatorio, opcional, erro, ajuda, extra, estreito, children }) {
  return (
    <label className={`${estilos.campo} ${estreito ? estilos.campoEstreito : ''}`}>
      <span className={estilos.rotulo}>
        <span>
          {rotulo} {obrigatorio && <span className={estilos.obrigatorio}>*</span>}
          {opcional && <span className={estilos.opcional}>(opcional)</span>}
        </span>
        {extra && <span className={estilos.contador}>{extra}</span>}
      </span>
      {children}
      {erro ? (
        <span className={estilos.erro} role="alert">
          {erro[0]}
        </span>
      ) : (
        ajuda && <span className={estilos.ajuda}>{ajuda}</span>
      )}
    </label>
  );
}
