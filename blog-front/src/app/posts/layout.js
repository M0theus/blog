import Cabecalho from '@/components/layout/Cabecalho';
import Rodape from '@/components/layout/Rodape';

export default function LayoutDosPosts({ children }) {
  return (
    <>
      <Cabecalho />
      {children}
      <Rodape />
    </>
  );
}
