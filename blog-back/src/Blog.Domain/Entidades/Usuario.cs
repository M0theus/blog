using Blog.Domain.Enums;

namespace Blog.Domain.Entidades;

public class Usuario
{
    public int Id { get; set; }
    public required string Nome { get; set; }
    public string? Email { get; set; }
    public string? SenhaHash { get; set; }
    public PapelUsuario Papel { get; set; } = PapelUsuario.Autor;
    public DateTime CriadoEm { get; set; }

    public List<Post> Posts { get; } = [];
}
