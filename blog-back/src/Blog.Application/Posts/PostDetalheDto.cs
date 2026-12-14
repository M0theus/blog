namespace Blog.Application.Posts;

public record PostDetalheDto(
    string Titulo,
    string Slug,
    string LinhaFina,
    string Conteudo,
    int TempoLeituraMin,
    DateTime PublicadoEm,
    AutorResumoDto Autor,
    TemaDto? TemaPrincipal,
    IReadOnlyList<TemaDto> Temas);

public record AutorResumoDto(string Nome);

public record TemaDto(string Nome, string Slug);
