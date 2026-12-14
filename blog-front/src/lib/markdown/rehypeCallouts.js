import { visit } from 'unist-util-visit';

const TIPOS = {
  DICA: 'Dica',
  ATENCAO: 'Atenção',
  ERRO: 'Erro',
  SUCESSO: 'Sucesso',
};

export default function rehypeCallouts() {
  return (arvore) => {
    visit(arvore, 'element', (no) => {
      if (no.tagName !== 'blockquote') return;

      const paragrafo = no.children.find((filho) => filho.type === 'element' && filho.tagName === 'p');
      const primeiroTexto = paragrafo?.children[0];
      if (primeiroTexto?.type !== 'text') return;

      const marcador = primeiroTexto.value.match(/^\[!(\w+)\]\s*/);
      if (!marcador) return;

      const tipo = marcador[1].toUpperCase();
      if (!TIPOS[tipo]) return;

      primeiroTexto.value = primeiroTexto.value.slice(marcador[0].length);
      paragrafo.children.unshift(
        {
          type: 'element',
          tagName: 'strong',
          properties: { className: ['callout-titulo'] },
          children: [{ type: 'text', value: TIPOS[tipo] }],
        },
        { type: 'text', value: ' — ' },
      );

      no.tagName = 'aside';
      no.properties = { ...no.properties, className: ['callout', `callout-${tipo.toLowerCase()}`] };
    });
  };
}
