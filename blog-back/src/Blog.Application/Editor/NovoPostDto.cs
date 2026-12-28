namespace Blog.Application.Editor;

public record NovoPostDto(
    string? Titulo,
    string? LinhaFina,
    int TemaPrincipalId,
    string? Conteudo);

public record PostCriadoDto(int Id, string Slug);

public record PostExcluidoDto(int Id, string Slug, bool EstavaPublicado);

public record TemaDoEditorDto(int Id, string Nome, string Slug);

public record PostParaEditarDto(
    int Id,
    string Titulo,
    string Slug,
    string LinhaFina,
    int? TemaPrincipalId,
    string Conteudo,
    string Status,
    bool Destaque,
    string Autor,
    int TempoLeituraMin,
    DateTime CriadoEm,
    DateTime? PublicadoEm,
    DateTime AtualizadoEm);
