# DQL Tech

Blog de computação e tecnologia, escrito e mantido por Matheus Sales.

O nome vem do DQL (Data Query Language), a parte do SQL que faz consultas: no blog, o leitor **consulta** os posts por uma barra em formato SQL.

O projeto também é um portfólio para praticar front-end, back-end, DevOps e dados.

## Stack

| Parte | Tecnologia | Hospedagem |
| --- | --- | --- |
| Front | Next.js (React, JavaScript) | Vercel |
| API | .NET, REST em camadas | Render (Docker) |
| Banco | PostgreSQL | Neon |

## Estrutura do repositório

```
blog/
├── blog-back/    API em .NET (Domain, Application, Infra, Web)
└── blog-front/   site em Next.js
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
   cd ../..
   ```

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

## Deploy

Tudo o que entra na `main` vai para o ar sozinho, pelo GitHub Actions (`.github/workflows/ci.yml`):

1. **CI, em todo pull request:** compila a API, roda os testes, monta a imagem Docker e faz o build do front.
2. **Depois do merge na `main`:** aplica as migrations e os dados iniciais na Neon e só então pede à Render para publicar a API nova.
3. **Front:** a Vercel publica a cada merge e cria uma prévia para cada pull request.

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