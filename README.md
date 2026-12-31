# DQL Tech

Blog de computação e tecnologia.

**No ar:** [dql-tech.vercel.app](https://dql-tech.vercel.app/) · **Versão:** 1.0.0

![Página inicial do DQL Tech](docs/capa.png)

O nome vem do DQL (Data Query Language), a parte do SQL que faz consultas. A referência aparece nos detalhes do visual, como a tabela de temas no formato de um `GROUP BY`.

O projeto também é um portfólio para praticar front-end, back-end, DevOps e dados.

## O que o blog faz

- **Para quem lê:** Home com a edição da semana, posts com sumário e blocos de código, Arquivo por ano, busca por título e tema (sem acento e sem maiúscula), tema claro e escuro, página Sobre.
- **Para quem escreve:** painel com login, editor em markdown com prévia fiel, rascunho, publicar, despublicar, destaque e exclusão. O site público mostra as mudanças na hora.
- **Para quem mantém:** deploy automático a cada merge, migrations aplicadas pelo pipeline, testes da camada de aplicação e tudo em planos gratuitos.

## Decisões técnicas

| Decisão | Por quê |
| --- | --- |
| **BFF com Next.js** | O navegador nunca fala com a API nem vê o token. O servidor do Next chama a API e guarda o JWT num cookie `httpOnly` |
| **ISR + `updateTag`** | As páginas públicas ficam 5 minutos em cache, então o leitor quase nunca espera a API gratuita acordar. Publicar algo pelo painel limpa o cache na hora |
| **API em camadas** | Domain, Application, Infrastructure e Api. As regras (slug, dono do post, destaque) ficam na Application e são testadas sem banco |
| **Slug fixo depois da 1ª publicação** | Links compartilhados nunca quebram, mesmo se o título mudar |
| **Destaque com índice único parcial** | O PostgreSQL garante que só exista um destaque. A troca acontece numa transação |
| **Busca com `unaccent` + `ILIKE`** | Simples para quem lê e suficiente para o tamanho do blog. Valores sempre como parâmetros, com `%` e `_` escapados |
| **Markdown com `rehype-sanitize`** | A página pública e a prévia usam o mesmo componente, e o HTML do texto é limpo antes de chegar à tela |

## Stack

| Parte | Tecnologia | Hospedagem |
| --- | --- | --- |
| Front | Next.js (React, JavaScript) | Vercel |
| API | .NET, REST em camadas | Render (Docker) |
| Banco | PostgreSQL | Neon |

## Estrutura do repositório

```
blog/
├── blog-back/    API em .NET (Domain, Application, Infrastructure, Api)
├── blog-front/   site em Next.js
└── docs/         imagens do README
```

## Rotas da API

| Método | Rota | O que devolve |
| --- | --- | --- |
| `GET` | `/health` | `Healthy` quando a API consegue consultar o banco |
| `GET` | `/posts?limite=10` | Os posts publicados mais recentes, em formato resumido (padrão 10, máximo 50) |
| `GET` | `/posts/destaque` | A edição da semana: o post em destaque ou, sem destaque, o mais recente |
| `GET` | `/posts/{slug}` | Um post publicado completo, com o texto em markdown. `404` para rascunho ou slug inexistente |
| `POST` | `/posts/{slug}/leituras` | Registra uma leitura, sem nenhum dado do leitor. `204` ou `404` |
| `GET` | `/temas` | Os temas com pelo menos um post publicado e a contagem de cada um |
| `GET` | `/arquivo` | Todos os posts publicados agrupados por ano (no fuso de Fortaleza). Devolve `{ total, anos }` |
| `GET` | `/busca?q=docker&tema=devops` | Busca nos posts publicados pelo título e/ou pelo tema. Devolve `{ total, posts }` |
| `POST` | `/auth/login` | Recebe `email` e `senha`. `200` com o token JWT, `401` sem dizer o motivo, `429` acima de 5 tentativas por minuto |

### Rotas do painel

Todas **exigem token** (`Authorization: Bearer`): sem token válido, `401`. O Autor só enxerga e altera os próprios posts; o Admin, todos. Post de outra pessoa responde `404`, como se não existisse.

| Método | Rota | O que faz |
| --- | --- | --- |
| `GET` | `/painel/posts` | Todos os posts, rascunhos inclusive, do mais recém-editado ao mais antigo |
| `POST` | `/painel/posts` | Cria um post, sempre como rascunho. `201` com `id` e `slug`, ou `400` com os erros de cada campo |
| `GET` | `/painel/posts/{id}` | O post completo para o editor |
| `PUT` | `/painel/posts/{id}` | Salva título, linha fina, tema e texto. `200`, `400` ou `404` |
| `POST` | `/painel/posts/{id}/publicar` | Coloca no ar. A data de publicação é gravada só na primeira vez |
| `POST` | `/painel/posts/{id}/despublicar` | Volta a rascunho e tira o destaque |
| `POST` | `/painel/posts/{id}/destaque` | Só Admin (`403` para Autor). Troca o destaque numa transação. Rascunho: `400` |
| `DELETE` | `/painel/posts/{id}` | Apaga de vez, com as leituras. `200` com `id`, `slug` e `estavaPublicado` |
| `GET` | `/painel/temas` | Todos os temas, inclusive sem posts, para o formulário |

## Páginas do site

| Página | Quem acessa | Cache |
| --- | --- | --- |
| `/` | Todos | 5 minutos (ISR) |
| `/arquivo` | Todos | 5 minutos (ISR) |
| `/sobre` | Todos | Estática |
| `/busca` | Todos. Fora do Google (`noindex`) | 5 minutos por combinação de busca |
| `/posts/{slug}` | Todos | 5 minutos (ISR) |
| `/entrar` | Quem escreve no blog. Fora do Google (`noindex`) | Nenhum |
| `/painel` | Só com sessão. Fora do Google (`noindex`) | Nenhum: cada pessoa vê uma lista diferente |
| `/painel/posts/novo` | Só com sessão | Nenhum |
| `/painel/posts/{id}/editar` | Só com sessão, e só o dono ou o Admin | Nenhum |

Endereços que não existem caem numa 404 própria, com busca e posts recentes. Um erro inesperado mostra uma página no visual do blog, com "Tentar de novo".

Todas as respostas do site levam cabeçalhos de segurança: `X-Frame-Options: DENY` (ninguém abre o blog num `<iframe>`), `X-Content-Type-Options: nosniff`, `Referrer-Policy: strict-origin-when-cross-origin` e uma `Permissions-Policy` que desliga câmera, microfone e localização.

## SEO e compartilhamento

- `/sitemap.xml` com todas as páginas e posts, atualizado junto com o cache dos posts.
- `/robots.txt` libera o site e bloqueia `/painel`, `/entrar`, `/busca` e `/api/`.
- Cada post tem uma imagem de compartilhamento (1200×630) gerada pelo Next.js com o título, o tema e o autor.
- O endereço público vem da variável `SITE_URL` (na Vercel, `https://dql-tech.vercel.app`). Sem ela, vale o domínio de produção que a própria Vercel informa e, no computador, `http://localhost:3000`.

## Busca

- **O que procura:** palavras no **título** e/ou um **tema**. O tema vale tanto o principal quanto as tags do fim do post.
- **Acentos e maiúsculas são ignorados:** "publicacao" encontra "Publicação". O texto digitado perde os acentos no C#, e o título, no PostgreSQL, com a extensão `unaccent` (migration `Unaccent`).
- **Várias palavras:** todas precisam estar no título.
- **Limites:** texto de até 100 caracteres, no máximo 5 palavras e 50 resultados. A resposta traz o `total`, então a página mostra "Mostrando 50 de 73" quando passa do limite.
- **Segurança:** os valores vão ao banco como parâmetros, nunca colados no SQL. `%` e `_` são escapados no `ILIKE`, e um tema com formato inválido devolve uma lista vazia sem consultar o banco.
- **Onde aparece:** a página `/busca` (o estado fica na URL, então o link pode ser compartilhado), o campo do cabeçalho (atalho `/`, lupa no celular), os temas da Home e as tags no fim de cada post.

## Editor de posts

- **Ciclo de vida:** todo post nasce **rascunho**. Publicar, despublicar e destacar são ações separadas de salvar (o botão "Salvar e publicar" faz as duas).
- **Slug:** gerado do título, sem acento e pontuação (`Ação & Coração` → `acao-coracao`). Repetido ganha `-2`, `-3`. `destaque` é reservado. Acompanha o título enquanto o post **nunca foi publicado**; depois da primeira publicação fica **fixo para sempre**, para não quebrar links.
- **Data de publicação:** gravada na primeira publicação. Despublicar e publicar de novo não muda a data.
- **Destaque:** um só post por vez, garantido por um índice único parcial no PostgreSQL. Despublicar ou excluir o destaque faz a Home mostrar o post mais recente.
- **Tempo de leitura:** calculado pelo PostgreSQL numa coluna gerada, cerca de 200 palavras por minuto (no mínimo 1).
- **Prévia:** usa os mesmos componentes da página pública, então mostra exatamente o que o leitor vai ver.
- **Segurança do markdown:** o `react-markdown` ignora HTML escrito no texto, e o `rehype-sanitize` limpa o resultado de novo, na página pública e na prévia.
- **Cache:** as páginas públicas ficam 5 minutos em cache, com a etiqueta `posts`. Publicar, despublicar, destacar, excluir ou salvar um post publicado chama `updateTag('posts')`, e o site mostra a mudança na hora.

## Autenticação

```
Navegador ──form──▶ Next.js (Server Action) ──POST /auth/login──▶ API
Navegador ◀── cookie httpOnly "dql_sessao" ── Next.js ◀── JWT ── API
```

- O navegador nunca vê o token nem o endereço da API: quem conversa com a API é o servidor do Next.js (padrão BFF).
- O cookie `dql_sessao` é `httpOnly` (o JavaScript da página não lê), `secure` em produção, `sameSite=lax` e vence junto com o token (8 horas).
- O token é assinado com HMAC-SHA256. Leva o id, o nome e o papel do usuário, nunca o e-mail.
- O `/painel` tem três barreiras: o `proxy.js` (sem cookie, vai para `/entrar`), o layout do painel (token vencido, vai para `/entrar`) e a API, a única que confere a assinatura.
- As senhas são guardadas com hash (`PasswordHasher` do ASP.NET), nunca em texto.

## Como rodar localmente

### Pré-requisitos

| Ferramenta | Versão usada | Observação |
| --- | --- | --- |
| Git | 2.55 | |
| .NET SDK | 11.0 | |
| Node.js | 24 | O Next.js precisa da 20.9 ou mais nova |
| PostgreSQL | 18 | No macOS, instalado pelo [Postgres.app](https://postgresapp.com/) |
| dotnet-ef | 11 | `dotnet tool install --global dotnet-ef` |

### Banco de dados

Com o PostgreSQL ligado, abra o `psql postgres` e crie o usuário e o banco do projeto:

```sql
CREATE USER blog_app WITH PASSWORD '<sua-senha-local>';
CREATE DATABASE blog OWNER blog_app;
```

Para conferir a conexão:

```bash
psql -h localhost -U blog_app -d blog
```

### API

Dentro de `blog-back`:

1. Guarde a connection string do banco local com o user-secrets (ela não vai para o repositório):

   ```bash
   cd src/Blog.Api
   dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=blog;Username=blog_app;Password=<sua-senha-local>"
   ```

   Guarde também a conta do autor e a chave que assina os tokens:

   ```bash
   dotnet user-secrets set "Autor:Email" "<seu-email>"
   dotnet user-secrets set "Autor:Senha" "<senha-com-12-ou-mais-caracteres>"
   dotnet user-secrets set "Jwt:Chave" "$(openssl rand -base64 48)"
   cd ../..
   ```

   Sem a `Jwt:Chave` (32 caracteres ou mais), a API não sobe.

2. Crie as tabelas e os dados iniciais (autor, temas e o primeiro post):

   ```bash
   dotnet ef database update --project src/Blog.Infrastructure --startup-project src/Blog.Api
   ```

3. Rode a API e confira:

   ```bash
   dotnet run --project src/Blog.Api
   ```

   - `GET /health` responde `Healthy` quando a API consegue falar com o banco.
   - `GET /posts/como-o-dql-tech-vai-ao-ar-sozinho` devolve o primeiro post.

4. Rode os testes:

   ```bash
   dotnet test blog.slnx
   ```

### Front

Dentro de `blog-front`:

1. Crie o `.env.local` a partir do exemplo e aponte o `API_URL` para a porta em que a API está rodando:

   ```bash
   cp .env.example .env.local
   ```

2. Instale as dependências e rode:

   ```bash
   npm install
   npm run dev
   ```

3. Abra `http://localhost:3000/posts/como-o-dql-tech-vai-ao-ar-sozinho`.
4. Para o painel, entre em `http://localhost:3000/entrar` com o e-mail e a senha do user-secrets.

## Deploy

Tudo o que entra na `main` vai para o ar sozinho, pelo GitHub Actions (`.github/workflows/ci.yml`):

1. **CI, em todo pull request:** compila a API, roda os testes, monta a imagem Docker e faz o build do front.
2. **Depois do merge na `main`:** aplica as migrations e os dados iniciais na Neon e só então pede à Render para publicar a API nova.
3. **Front:** a Vercel publica a cada merge e cria uma prévia para cada pull request.

### Variáveis e segredos: qual fica em qual lugar

Cada lugar só recebe o que usa. O deploy hook da Render não leva nenhum segredo: a API lê as variáveis do Environment da própria Render.

| Segredo | Mac (user-secrets / `.env.local`) | GitHub Actions | Render | Vercel |
| --- | --- | --- | --- | --- |
| Connection string do banco | `ConnectionStrings:Default` | `NEON_CONNECTION_STRING` (migrations) | `ConnectionStrings__Default` | — |
| E-mail do autor | `Autor:Email` | `AUTOR_EMAIL` (dados iniciais) | — | — |
| Senha do autor | `Autor:Senha` | `AUTOR_SENHA` (dados iniciais) | — | — |
| Chave do JWT | `Jwt:Chave` | — | `Jwt__Chave` | — |
| Deploy hook | — | `RENDER_DEPLOY_HOOK_URL` | — | — |
| Endereço da API | `API_URL` | — | — | `API_URL` |
| Endereço do site | `SITE_URL` | — | — | `SITE_URL` |

- No .NET, `:` (user-secrets) vira `__` (dois underlines) em variável de ambiente.
- A senha do autor e a chave do JWT de produção são diferentes das locais.
- Trocar a `Jwt__Chave` desloga todo mundo: os tokens antigos passam a ser recusados.

As páginas dos posts ficam em cache na Vercel por 5 minutos. Assim, o leitor quase nunca espera a API do plano gratuito acordar.

## Padrões do repositório

### Commits

Seguimos o [Conventional Commits](https://www.conventionalcommits.org/pt-br/): `tipo(área): descrição`.

| Tipo | Quando usar |
| --- | --- |
| `feat` | Nova funcionalidade |
| `fix` | Correção de erro |
| `chore` | Manutenção, configuração, dependências |
| `docs` | Documentação |
| `refactor` | Mudança de código sem mudar o comportamento |
| `test` | Testes |
| `ci` | Pipeline do GitHub Actions |

As áreas são `api` e `front`. Exemplo: `feat(api): adiciona rota /health`.

### Branches

O mesmo tipo do commit e um nome curto, tudo em minúsculas, com hífens: `feat/api-health`, `chore/front-nextjs`, `docs/readme`.

### Regras

- A `main` é protegida: tudo entra por pull request.
- Nenhum segredo vai para o repositório: senhas, chaves, IPs, caminhos locais ou URLs privadas.
  - No back, os segredos ficam no `dotnet user-secrets`.
  - No front, ficam no `.env.local`.
  - As variáveis necessárias ficam documentadas, sem valores reais, nos arquivos `.env.example`.

## Próximos passos

- Autores convidados, com a página de cada autor (a tabela `usuarios` já tem os papéis e a `bio`).
- "Carregar mais" na busca e no Arquivo quando passarem de 50 e 500 posts.
- Upload de imagens nos posts.
- Página de métricas: leituras por post e buscas mais feitas.
- Domínio próprio (só trocar o `SITE_URL`).
- Uma `Content-Security-Policy` completa, liberando um por um os scripts do Next, do tema e das fontes.
