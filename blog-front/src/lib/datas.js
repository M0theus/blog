const FUSO = 'America/Fortaleza';

export function formatarDataCurta(iso) {
  const partes = new Intl.DateTimeFormat('pt-BR', {
    day: '2-digit',
    month: 'short',
    year: 'numeric',
    timeZone: FUSO,
  }).formatToParts(new Date(iso));

  const parte = (tipo) => partes.find((p) => p.type === tipo)?.value ?? '';
  return `${parte('day')} ${parte('month').replace('.', '')} ${parte('year')}`.toUpperCase();
}

export function formatarMesAtual() {
  return new Intl.DateTimeFormat('pt-BR', { month: 'long', year: 'numeric', timeZone: FUSO })
    .format(new Date())
    .toUpperCase();
}
