import ReactMarkdown from 'react-markdown';
import remarkGfm from 'remark-gfm';
import rehypeHighlight from 'rehype-highlight';
import rehypeCallouts from '@/lib/markdown/rehypeCallouts';
import BlocoDeCodigo from './BlocoDeCodigo';
import styles from './ConteudoDoPost.module.css';

export default function ConteudoDoPost({ markdown }) {
  return (
    <div className={styles.conteudo}>
      <ReactMarkdown
        remarkPlugins={[remarkGfm]}
        rehypePlugins={[rehypeHighlight, rehypeCallouts]}
        components={{ pre: BlocoDeCodigo }}
      >
        {markdown}
      </ReactMarkdown>
    </div>
  );
}
