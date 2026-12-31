import { buscarNaApi } from '@/lib/api';

export async function obterArquivo() {
  return (await buscarNaApi('/arquivo', { tags: ['posts'] })) ?? { total: 0, anos: [] };
}
