function normalizar(texto) {
  return Array.from(texto, (letra) => letra.normalize('NFD')[0].toLowerCase()).join('');
}

export function palavrasDaBusca(q) {
  return normalizar(q ?? '')
    .split(/\s+/)
    .filter(Boolean)
    .slice(0, 5);
}

export function marcarPalavras(titulo, palavras) {
  if (!palavras?.length) return [{ texto: titulo, marcado: false }];

  const letras = Array.from(titulo);
  const normalizado = normalizar(titulo);
  const marcado = new Array(letras.length).fill(false);

  for (const palavra of palavras) {
    let inicio = normalizado.indexOf(palavra);
    while (inicio !== -1) {
      for (let i = inicio; i < inicio + palavra.length; i++) marcado[i] = true;
      inicio = normalizado.indexOf(palavra, inicio + palavra.length);
    }
  }

  const pedacos = [];
  letras.forEach((letra, i) => {
    const ultimo = pedacos[pedacos.length - 1];
    if (ultimo && ultimo.marcado === marcado[i]) ultimo.texto += letra;
    else pedacos.push({ texto: letra, marcado: marcado[i] });
  });
  return pedacos;
}
