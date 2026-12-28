using Blog.Application.Painel;
using Blog.Domain.Entidades;
using Blog.Domain.Enums;

namespace Blog.Application.Editor;

public static class RegrasDoPost
{
    public const int TamanhoMaximoDoTitulo = 200;
    public const int TamanhoMaximoDaLinhaFina = 300;
    public const int TamanhoMaximoDoTexto = 100_000;

    private static readonly HashSet<string> SlugsReservados = ["destaque"];

    public static bool PodeMexer(UsuarioAtual usuario, Post post) =>
        usuario.Papel == PapelUsuario.Admin || post.AutorId == usuario.Id;

    public static async Task<(CamposDoPost Campos, Dictionary<string, string[]> Erros)> ValidarAsync(
        NovoPostDto pedido, IEditorDePosts editor, CancellationToken ct)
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

        return (new CamposDoPost(titulo, linhaFina, pedido.TemaPrincipalId, conteudo), erros);
    }

    public static async Task<string> GerarSlugLivreAsync(
        string titulo, IEditorDePosts editor, int? ignorarPostId, CancellationToken ct)
    {
        var baseDoSlug = GeradorDeSlug.Gerar(titulo);
        var candidato = baseDoSlug;

        for (var n = 2;
             SlugsReservados.Contains(candidato) || await editor.SlugEmUsoAsync(candidato, ignorarPostId, ct);
             n++)
        {
            candidato = $"{baseDoSlug}-{n}";
        }

        return candidato;
    }

    public static void DefinirTemaPrincipal(Post post, int temaId)
    {
        var atual = post.Temas.FirstOrDefault(t => t.Principal);
        if (atual?.TemaId == temaId) return;

        if (atual is not null)
            post.Temas.Remove(atual);

        var jaLigado = post.Temas.FirstOrDefault(t => t.TemaId == temaId);
        if (jaLigado is not null)
            jaLigado.Principal = true;
        else
            post.Temas.Add(new PostTema { TemaId = temaId, Principal = true });
    }

    public static PostParaEditarDto ParaEditar(Post post) => new(
        post.Id,
        post.Titulo,
        post.Slug,
        post.LinhaFina,
        post.Temas.FirstOrDefault(t => t.Principal)?.TemaId,
        post.Conteudo,
        post.Status.ToString(),
        post.Destaque,
        post.Autor.Nome,
        post.TempoLeituraMin,
        post.CriadoEm,
        post.PublicadoEm,
        post.AtualizadoEm);
}

public record CamposDoPost(string Titulo, string LinhaFina, int TemaPrincipalId, string Conteudo);
