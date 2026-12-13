namespace Blog.Domain.Entidades;

public class Leitura
{
    public int Id { get; set; }
    public DateTime LidoEm { get; set; }

    public int PostId { get; set; }
    public Post Post { get; set; } = null!;
}
