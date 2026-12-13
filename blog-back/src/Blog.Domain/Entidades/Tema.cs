namespace Blog.Domain.Entidades;

public class Tema
{
    public int Id { get; set; }
    public required string Nome { get; set; }
    public required string Slug { get; set; }

    public List<PostTema> Posts { get; } = [];
}
