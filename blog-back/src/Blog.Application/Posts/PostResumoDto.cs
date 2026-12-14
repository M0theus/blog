namespace Blog.Application.Posts;

public record PostResumoDto(
    string Titulo,
    string Slug,
    string LinhaFina,
    int TempoLeituraMin,
    DateTime PublicadoEm,
    TemaDto? TemaPrincipal);
