'use client';

import Link from 'next/link';
import { useRouter } from 'next/navigation';
import { useActionState, useEffect, useState, useTransition } from 'react';
import ConfirmarExclusao from '@/components/painel/ConfirmarExclusao';
import { despublicarPost, destacarPost, excluirPost } from '../../acoes';
import PreviaDoPost from './PreviaDoPost';
import estilos from '../../editor.module.css';

function contarPalavras(texto) {
  return texto.split(/\s+/).filter(Boolean).length;
}

function camposDe(post) {
  return {
    titulo: post.titulo,
    linhaFina: post.linhaFina ?? '',
    temaPrincipalId: post.temaPrincipalId ?? '',
    conteudo: post.conteudo,
  };
}

function temAlteracoes(campos, salvo) {
  return (
    campos.titulo.trim() !== salvo.titulo ||
    campos.linhaFina.trim() !== (salvo.linhaFina ?? '') ||
    Number(campos.temaPrincipalId) !== salvo.temaPrincipalId ||
    campos.conteudo !== salvo.conteudo
  );
}

function formatarHora(iso) {
  return new Intl.DateTimeFormat('pt-BR', {
    hour: '2-digit',
    minute: '2-digit',
    timeZone: 'America/Fortaleza',
  }).format(new Date(iso));
}

export default function EditorDoPost({ postInicial, temas, salvar, ehAdmin }) {
  const [estado, acao, salvando] = useActionState(salvar, {
    post: postInicial,
    erros: {},
    erroGeral: null,
    salvoEm: null,
  });
  const [campos, setCampos] = useState(() => camposDe(postInicial));
  const [aba, setAba] = useState('escrever');
  const router = useRouter();
  const [mudandoEstado, iniciar] = useTransition();
  const [erroDaAcao, setErroDaAcao] = useState(null);
  const [excluindo, setExcluindo] = useState(false);

  const salvo =
    Date.parse(postInicial.atualizadoEm) > Date.parse(estado.post.atualizadoEm) ? postInicial : estado.post;
  const alterado = temAlteracoes(campos, salvo);
  const palavras = contarPalavras(campos.conteudo);
  const erros = estado.erros;

  useEffect(() => {
    if (!alterado) return undefined;

    const avisar = (evento) => evento.preventDefault();
    window.addEventListener('beforeunload', avisar);
    return () => window.removeEventListener('beforeunload', avisar);
  }, [alterado]);

  function mudar(evento) {
    const { name, value } = evento.target;
    setCampos((atuais) => ({ ...atuais, [name]: value }));
  }

  function confirmarSaida(evento) {
    if (alterado && !window.confirm('Você tem alterações não salvas. Sair mesmo assim?')) {
      evento.preventDefault();
    }
  }

  function executar(acao) {
    setErroDaAcao(null);
    iniciar(async () => {
      const resultado = await acao(salvo.id);
      if (resultado?.erro) setErroDaAcao(resultado.erro);
      else router.refresh();
    });
  }

  const publicado = salvo.status === 'Publicado';
  const ocupado = salvando || mudandoEstado;

  const tema = temas.find((t) => t.id === Number(campos.temaPrincipalId));

  return (
    <form action={acao} className={estilos.editor}>
      <div className={estilos.barraDoEditor}>
        <Link href="/painel" className={estilos.voltar} onClick={confirmarSaida}>
          ← Voltar para os posts
        </Link>
        <span className={alterado ? estilos.naoSalvo : estilos.salvo} role="status">
          {alterado ? 'Alterações não salvas' : 'Tudo salvo'}
        </span>
      </div>

      <div className={estilos.colunas}>
        <section className={estilos.principal}>
          <label className={estilos.campo}>
            <span className={estilos.rotulo}>Título</span>
            <input
              type="text"
              name="titulo"
              value={campos.titulo}
              onChange={mudar}
              maxLength={200}
              aria-invalid={Boolean(erros.titulo)}
              className={`${estilos.entrada} ${estilos.entradaTitulo}`}
            />
            {erros.titulo && <span className={estilos.erro} role="alert">{erros.titulo[0]}</span>}
          </label>

          <label className={estilos.campo}>
            <span className={estilos.rotulo}>Linha fina</span>
            <input
              type="text"
              name="linhaFina"
              value={campos.linhaFina}
              onChange={mudar}
              maxLength={300}
              aria-invalid={Boolean(erros.linhaFina)}
              className={estilos.entrada}
            />
            {erros.linhaFina && <span className={estilos.erro} role="alert">{erros.linhaFina[0]}</span>}
          </label>

          <div className={estilos.caixaDoTexto}>
            <div className={estilos.abas} role="tablist">
              <div>
                <button
                  type="button"
                  role="tab"
                  aria-selected={aba === 'escrever'}
                  className={aba === 'escrever' ? estilos.abaAtiva : estilos.aba}
                  onClick={() => setAba('escrever')}
                >
                  Escrever
                </button>
                <button
                  type="button"
                  role="tab"
                  aria-selected={aba === 'previa'}
                  className={aba === 'previa' ? estilos.abaAtiva : estilos.aba}
                  onClick={() => setAba('previa')}
                >
                  Prévia
                </button>
              </div>
              <span className={estilos.contador}>
                {palavras} palavras · ~{Math.max(1, Math.round(palavras / 200))} min
              </span>
            </div>

            <textarea
              name="conteudo"
              aria-label="Texto em markdown"
              value={campos.conteudo}
              onChange={mudar}
              hidden={aba !== 'escrever'}
              aria-invalid={Boolean(erros.conteudo)}
              className={estilos.textoDoPost}
            />

            {aba === 'previa' && (
              <PreviaDoPost
                campos={campos}
                tema={tema}
                autor={salvo.autor}
                publicadoEm={salvo.publicadoEm}
                minutos={Math.max(1, Math.round(palavras / 200))}
              />
            )}

            <p className={estilos.rodapeDaCaixa}>
              Markdown · callouts: [!DICA] [!ATENCAO] [!ERRO] [!SUCESSO]
            </p>
          </div>
          {erros.conteudo && <span className={estilos.erro} role="alert">{erros.conteudo[0]}</span>}
        </section>

        <aside className={estilos.lateral}>
          <div className={estilos.cartao}>
            <div className={estilos.linhaDoStatus}>
              <span className={estilos.rotuloMono}>Status</span>
              <span className={salvo.status === 'Publicado' ? estilos.selloPublicado : estilos.selloRascunho}>
                {salvo.status}
              </span>
            </div>

            <button type="submit" className={estilos.botaoPrincipal} disabled={ocupado || !alterado}>
              {salvando ? 'Salvando…' : 'Salvar'}
            </button>

            {publicado ? (
              <>
                {ehAdmin && !salvo.destaque && (
                  <button
                    type="button"
                    className={estilos.botaoDestacar}
                    disabled={ocupado || alterado}
                    onClick={() => executar(destacarPost)}
                  >
                    Destacar na Home
                  </button>
                )}
                {salvo.destaque && <p className={estilos.emDestaque}>★ Este é o destaque da Home</p>}
                <button
                  type="button"
                  className={estilos.botaoNeutro}
                  disabled={ocupado || alterado}
                  onClick={() => executar(despublicarPost)}
                >
                  Despublicar
                </button>
                {alterado && <p className={estilos.dica}>Salve antes de mudar o status.</p>}
              </>
            ) : (
              <button
                type="submit"
                name="intencao"
                value="publicar"
                className={estilos.botaoPublicar}
                disabled={ocupado}
              >
                {alterado ? 'Salvar e publicar' : 'Publicar'}
              </button>
            )}

            {estado.erroGeral && <p className={estilos.erroGeral} role="alert">{estado.erroGeral}</p>}
            {erroDaAcao && !excluindo && <p className={estilos.erroGeral} role="alert">{erroDaAcao}</p>}

            <p className={estilos.dica}>
              {estado.salvoEm ? `Salvo hoje, às ${formatarHora(estado.salvoEm)}.` : 'Nenhuma alteração nesta visita.'}
            </p>
          </div>

          <div className={estilos.cartao}>
            <label className={estilos.campo}>
              <span className={estilos.rotulo}>Tema principal</span>
              <select
                name="temaPrincipalId"
                value={campos.temaPrincipalId}
                onChange={mudar}
                aria-invalid={Boolean(erros.temaPrincipalId)}
                className={estilos.entrada}
              >
                {!campos.temaPrincipalId && (
                  <option value="" disabled>
                    Escolha um tema
                  </option>
                )}
                {temas.map((t) => (
                  <option key={t.id} value={t.id}>
                    {t.nome}
                  </option>
                ))}
              </select>
              {erros.temaPrincipalId && (
                <span className={estilos.erro} role="alert">{erros.temaPrincipalId[0]}</span>
              )}
            </label>

            <div className={estilos.campo}>
              <span className={estilos.rotulo}>Endereço</span>
              <code className={estilos.endereco}>/posts/{salvo.slug}</code>
              <span className={estilos.ajuda}>
                {salvo.publicadoEm
                  ? 'Fixo: este post já foi publicado, e os links dele não podem quebrar.'
                  : 'Acompanha o título enquanto o post nunca foi publicado.'}
              </span>
            </div>
          </div>

          <button type="button" className={estilos.botaoExcluir} disabled={ocupado} onClick={() => setExcluindo(true)}>
            Excluir post
          </button>
        </aside>
      </div>

      {excluindo && (
        <ConfirmarExclusao
          post={salvo}
          pendente={mudandoEstado}
          erro={erroDaAcao}
          aoCancelar={() => {
            setExcluindo(false);
            setErroDaAcao(null);
          }}
          aoConfirmar={() => executar(excluirPost)}
        />
      )}
    </form>
  );
}
