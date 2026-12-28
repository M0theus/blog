namespace Blog.Application.Editor;

public record NovoPostDto(
    string? Titulo,
    string? LinhaFina,
    int TemaPrincipalId,
    string? Conteudo);

public record PostCriadoDto(int Id, string Slug);

public record TemaDoEditorDto(int Id, string Nome, string Slug);
