export const DURANTE_O_BUILD = process.env.NEXT_PHASE === 'phase-production-build';

export async function buscarNaApi(caminho, { tags = [] } = {}) {
  const resposta = await fetch(`${process.env.API_URL}${caminho}`, {
    next: { revalidate: 300, tags },
    signal: DURANTE_O_BUILD ? AbortSignal.timeout(15000) : undefined,
  });

  if (resposta.status === 404) {
    return null;
  }

  if (!resposta.ok) {
    throw new Error(`A API respondeu ${resposta.status} em ${caminho}.`);
  }

  return resposta.json();
}
