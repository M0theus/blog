namespace Blog.Domain.Entidades;

public class PostTema
{
    public int PostId { get; set; }
    public Post Post { get; set; } = null!;

    public int TemaId { get; set; }
    public Tema Tema { get; set; } = null!;

    public bool Principal { get; set; }
}
