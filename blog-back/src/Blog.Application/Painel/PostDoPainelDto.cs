namespace Blog.Application.Painel;

public record PostDoPainelDto(
    int Id,
    string Titulo,
    string Slug,
    string Status,
    bool Destaque,
    string Autor,
    DateTime CriadoEm,
    DateTime? PublicadoEm,
    DateTime AtualizadoEm);
