function enderecoDoSite() {
  const producaoNaVercel = process.env.VERCEL_PROJECT_PRODUCTION_URL;
  const endereco =
    process.env.SITE_URL ?? (producaoNaVercel ? `https://${producaoNaVercel}` : 'http://localhost:3000');
  return endereco.replace(/\/$/, '');
}

export const site = {
  nome: 'DQL Tech',
  autor: 'Matheus Sales',
  repositorio: 'https://github.com/M0theus/blog',
  url: enderecoDoSite(),
  redes: [
    { nome: 'GitHub', url: 'https://github.com/M0theus' },
    { nome: 'LinkedIn', url: 'https://www.linkedin.com/in/matheus-sales-0961532b7' },
  ],
};
