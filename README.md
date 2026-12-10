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

## Como rodar localmente

Em construção. Esta seção será preenchida junto com o ambiente local, a API e o front.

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
