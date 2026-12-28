using Blog.Domain.Entidades;
using Blog.Domain.Enums;

namespace Blog.Application.Editor;

public class CriarRascunho(IEditorDePosts editor)
{
    public const int TamanhoMaximoDoTitulo = 200;
    public const int TamanhoMaximoDaLinhaFina = 300;
    public const int TamanhoMaximoDoTexto = 100_000;

    private static readonly HashSet<string> SlugsReservados = ["destaque"];

    public async Task<ResultadoDoEditor<PostCriadoDto>> ExecutarAsync(int autorId, NovoPostDto pedido, CancellationToken ct)
    {
        var titulo = pedido.Titulo?.Trim() ?? string.Empty;
        var linhaFina = pedido.LinhaFina?.Trim() ?? string.Empty;
        var conteudo = pedido.Conteudo ?? string.Empty;

        var erros = new Dictionary<string, string[]>();

        if (titulo.Length == 0)
            erros["titulo"] = ["Escreva um título."];
        else if (titulo.Length > TamanhoMaximoDoTitulo)
            erros["titulo"] = [$"O título pode ter até {TamanhoMaximoDoTitulo} caracteres."];

        if (linhaFina.Length > TamanhoMaximoDaLinhaFina)
            erros["linhaFina"] = [$"A linha fina pode ter até {TamanhoMaximoDaLinhaFina} caracteres."];

        if (string.IsNullOrWhiteSpace(conteudo))
            erros["conteudo"] = ["Escreva o texto do post."];
        else if (conteudo.Length > TamanhoMaximoDoTexto)
            erros["conteudo"] = [$"O texto pode ter até {TamanhoMaximoDoTexto:N0} caracteres."];

        if (!await editor.TemaExisteAsync(pedido.TemaPrincipalId, ct))
            erros["temaPrincipalId"] = ["Escolha um tema."];

        if (erros.Count > 0)
            return ResultadoDoEditor<PostCriadoDto>.Falha(erros);

        var post = new Post
        {
            AutorId = autorId,
            Titulo = titulo,
            Slug = await GerarSlugLivreAsync(titulo, ct),
            LinhaFina = linhaFina,
            Conteudo = conteudo,
            Status = StatusPost.Rascunho,
            Destaque = false,
            PublicadoEm = null,
            CriadoEm = DateTime.UtcNow,
        };
        post.Temas.Add(new PostTema { TemaId = pedido.TemaPrincipalId, Principal = true });

        await editor.AdicionarAsync(post, ct);
        return ResultadoDoEditor<PostCriadoDto>.Sucesso(new PostCriadoDto(post.Id, post.Slug));
    }

    private async Task<string> GerarSlugLivreAsync(string titulo, CancellationToken ct)
    {
        var baseDoSlug = GeradorDeSlug.Gerar(titulo);
        var candidato = baseDoSlug;

        for (var n = 2; SlugsReservados.Contains(candidato) || await editor.SlugEmUsoAsync(candidato, ct); n++)
            candidato = $"{baseDoSlug}-{n}";

        return candidato;
    }
}
