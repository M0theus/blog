using Blog.Application.Posts;

namespace Blog.Application.Busca;

public record ResultadoDaBuscaDto(int Total, IReadOnlyList<PostResumoDto> Posts);
