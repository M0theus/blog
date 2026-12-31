
export const TAMANHO = { width: 1200, height: 630 };

const CORES = {
  papel: '#F4EFE6',
  tinta: '#1B1A17',
  suave: '#5E584E',
  terracota: '#B83D0B',
};

async function carregarFonte(familia, peso, texto) {
  try {
    const css = await (
      await fetch(
        `https://fonts.googleapis.com/css2?family=${familia}:wght@${peso}&text=${encodeURIComponent(texto)}`,
      )
    ).text();
    const endereco = css.match(/src: url\((.+?)\) format\('(?:opentype|truetype)'\)/)?.[1];
    if (!endereco) return null;
    return await (await fetch(endereco)).arrayBuffer();
  } catch {
    return null;
  }
}

export async function opcoesDeFonte(titulo, rodape) {
  const [fraunces, mono] = await Promise.all([
    carregarFonte('Fraunces', 700, `${titulo}DQL;Tech`),
    carregarFonte('IBM+Plex+Mono', 500, rodape),
  ]);

  const fontes = [];
  if (fraunces) fontes.push({ name: 'Fraunces', data: fraunces, weight: 700, style: 'normal' });
  if (mono) fontes.push({ name: 'Plex Mono', data: mono, weight: 500, style: 'normal' });
  return fontes;
}

function tamanhoDoTitulo(titulo) {
  if (titulo.length > 80) return 56;
  if (titulo.length > 50) return 64;
  return 72;
}

export function Cartao({ sobretitulo, titulo, assinatura }) {
  return (
    <div
      style={{
        width: '100%',
        height: '100%',
        display: 'flex',
        flexDirection: 'column',
        justifyContent: 'space-between',
        padding: '72px 80px',
        background: CORES.papel,
        color: CORES.tinta,
        borderBottom: `16px solid ${CORES.terracota}`,
      }}
    >
      <div style={{ display: 'flex', fontFamily: 'Plex Mono', fontSize: 26, letterSpacing: 2, color: CORES.terracota }}>
        {sobretitulo}
      </div>

      <div
        style={{
          display: 'flex',
          fontFamily: 'Fraunces',
          fontWeight: 700,
          fontSize: tamanhoDoTitulo(titulo),
          lineHeight: 1.08,
          maxWidth: 1000,
        }}
      >
        {titulo}
      </div>

      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'baseline' }}>
        <div style={{ display: 'flex', fontFamily: 'Fraunces', fontWeight: 700, fontSize: 40 }}>
          DQL<span style={{ color: CORES.terracota }}>;</span>&nbsp;Tech
        </div>
        <div style={{ display: 'flex', fontFamily: 'Plex Mono', fontSize: 24, color: CORES.suave }}>{assinatura}</div>
      </div>
    </div>
  );
}
