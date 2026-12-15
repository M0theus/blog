import { buscarNaApi } from '@/lib/api';

export async function obterTemas() {
  return (await buscarNaApi('/temas', { tags: ['posts', 'temas'] })) ?? [];
}
