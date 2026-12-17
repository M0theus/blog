namespace Blog.Application.Autenticacao;

public class Entrar(IUsuarioRepositorio usuarios, IHasherDeSenha hasher, IGeradorDeToken gerador)
{
    private static string? hashDeQuemNaoExiste;

    public async Task<TokenDto?> ExecutarAsync(string? email, string? senha, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
            return null;

        var usuario = await usuarios.ObterPorEmailAsync(email.Trim().ToLowerInvariant(), ct);

        var hash = usuario?.SenhaHash ?? (hashDeQuemNaoExiste ??= hasher.Gerar(Guid.NewGuid().ToString()));
        var senhaConfere = hasher.Verificar(hash, senha);

        if (usuario?.SenhaHash is null || !senhaConfere)
            return null;

        return gerador.Gerar(usuario);
    }
}
