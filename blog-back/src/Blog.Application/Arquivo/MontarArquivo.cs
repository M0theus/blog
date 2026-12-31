using Blog.Application.Posts;

namespace Blog.Application.Arquivo;

public class MontarArquivo(IListagemDePosts listagem)
{
    public const int LimiteDePosts = 500;

    private static readonly TimeSpan FusoDoBlog = TimeSpan.FromHours(-3);

    public async Task<ArquivoDto> ExecutarAsync(CancellationToken ct)
    {
        var posts = await listagem.ListarPublicadosAsync(LimiteDePosts, ct);

        var anos = posts
            .GroupBy(p => AnoLocal(p.PublicadoEm))
            .OrderByDescending(grupo => grupo.Key)
            .Select(grupo => new AnoDoArquivoDto(grupo.Key, grupo.Count(), grupo.ToList()))
            .ToList();

        return new ArquivoDto(posts.Count, anos);
    }

    private static int AnoLocal(DateTime publicadoEmUtc) => (publicadoEmUtc + FusoDoBlog).Year;
}
