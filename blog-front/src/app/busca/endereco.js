export function montarEnderecoDaBusca({ q, tema }) {
  const parametros = new URLSearchParams();
  if (q?.trim()) parametros.set('q', q.trim());
  if (tema) parametros.set('tema', tema);

  const texto = parametros.toString();
  return texto ? `/busca?${texto}` : '/busca';
}
