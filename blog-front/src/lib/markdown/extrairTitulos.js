import { toString } from 'hast-util-to-string';
import rehypeSlug from 'rehype-slug';
import remarkGfm from 'remark-gfm';
import remarkParse from 'remark-parse';
import remarkRehype from 'remark-rehype';
import { unified } from 'unified';
import { visit } from 'unist-util-visit';

const processador = unified().use(remarkParse).use(remarkGfm).use(remarkRehype).use(rehypeSlug);

const NIVEIS = { h2: 2, h3: 3 };

export function extrairTitulos(markdown) {
  const arvore = processador.runSync(processador.parse(markdown));
  const titulos = [];

  visit(arvore, 'element', (no) => {
    const nivel = NIVEIS[no.tagName];
    if (nivel) {
      titulos.push({ nivel, texto: toString(no), id: no.properties.id });
    }
  });

  return titulos;
}
