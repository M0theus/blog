using Blog.Domain.Enums;

namespace Blog.Domain.Entidades;

public class Post
{
    public int Id { get; set; }
    public required string Titulo { get; set; }
    public required string Slug { get; set; }
    public required string LinhaFina { get; set; }

    public required string Conteudo { get; set; }

    public int TempoLeituraMin { get; private set; }

    public StatusPost Status { get; set; } = StatusPost.Rascunho;

    public bool Destaque { get; set; }

    public DateTime CriadoEm { get; set; }

    public DateTime? PublicadoEm { get; set; }

    public DateTime AtualizadoEm { get; set; }

    public int AutorId { get; set; }
    public Usuario Autor { get; set; } = null!;

    public List<PostTema> Temas { get; } = [];
    public List<Leitura> Leituras { get; } = [];
}
