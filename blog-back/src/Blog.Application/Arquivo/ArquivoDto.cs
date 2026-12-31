using Blog.Application.Posts;

namespace Blog.Application.Arquivo;

public record ArquivoDto(int Total, IReadOnlyList<AnoDoArquivoDto> Anos);

public record AnoDoArquivoDto(int Ano, int Total, IReadOnlyList<PostResumoDto> Posts);
