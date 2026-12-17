using System.Text;

namespace Blog.Infrastructure.Seguranca;

public class ConfiguracaoJwt
{
    public string Chave { get; init; } = string.Empty;
    public string Emissor { get; init; } = string.Empty;
    public string Publico { get; init; } = string.Empty;
    public int DuracaoEmHoras { get; init; } = 8;

    public void Validar()
    {
        if (Encoding.UTF8.GetByteCount(Chave) < 32)
            throw new InvalidOperationException("Jwt:Chave precisa ter pelo menos 32 caracteres.");

        if (string.IsNullOrWhiteSpace(Emissor) || string.IsNullOrWhiteSpace(Publico))
            throw new InvalidOperationException("Jwt:Emissor e Jwt:Publico precisam estar configurados.");
    }
}
