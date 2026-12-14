namespace Blog.Infrastructure.Data.Seed;

// O texto do primeiro post, em markdown. Revise e mude à vontade antes de subir.
public static class PrimeiroPost
{
    public const string Conteudo = """
        Este blog roda inteiro em planos gratuitos, e cada mudança que eu aprovo no GitHub chega ao ar sozinha, em poucos minutos. Neste primeiro post, conto como montei essa fundação antes de escrever qualquer linha de conteúdo.

        ## As três partes

        | Parte | Onde roda |
        | --- | --- |
        | Front em Next.js | Vercel |
        | API em .NET | Render, num contêiner Docker |
        | Banco PostgreSQL | Neon |

        O leitor quase nunca espera a API acordar: as páginas ficam em cache na Vercel, e a API só é chamada quando o cache precisa ser atualizado.

        ## O caminho de um merge

        1. A CI compila a API, monta a imagem Docker e faz o build do front.
        2. Se tudo passar, as migrations do EF Core rodam na Neon.
        3. Só então a Render publica a API nova.

        O passo 2 é o que mais importa: o banco precisa estar pronto antes da API que depende dele.

        ```yaml
        - name: Aplica as migrations na Neon
          env:
            ConnectionStrings__Default: ${{ secrets.NEON_CONNECTION_STRING }}
          run: dotnet ef database update --project src/Blog.Infrastructure --startup-project src/Blog.Api
        ```

        ## O bug das aspas

        Na primeira vez que a API subiu na Render, o `/health` respondia `Unhealthy` em 0,3 milissegundo. Rápido demais para ter tentado falar com o banco. O motivo: eu tinha colado a connection string com aspas, e a Render guarda o valor exatamente como foi digitado. Perdi algumas horas nisso haha

        > [!DICA]
        > Troque a checagem padrão do health check por uma consulta de verdade (`SELECT 1`). Assim, quando falhar, o log mostra o motivo, e não só `Unhealthy`.

        > [!ATENCAO]
        > Connection strings e URLs de deploy vão nos segredos do GitHub e nas variáveis da Render, nunca no repositório.

        ## O que vem agora

        Com a fundação pronta, o próximo passo é o que você está lendo agora: a página de um post.
        """;
}
