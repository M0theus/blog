using Blog.Application.Autenticacao;
using Blog.Domain.Entidades;
using Blog.Domain.Enums;

namespace Blog.Application.Tests;

public class EntrarTests
{
    private const string Email = "matheus@exemplo.com";
    private const string Senha = "uma-senha-bem-longa";

    [Fact]
    public async Task Email_e_senha_certos_devolvem_o_token()
    {
        var token = await CriarCasoDeUso().ExecutarAsync(Email, Senha, CancellationToken.None);

        Assert.NotNull(token);
        Assert.Equal("token-do-usuario-1", token.Token);
    }

    [Fact]
    public async Task Email_com_maiusculas_e_espacos_tambem_entra()
    {
        var token = await CriarCasoDeUso().ExecutarAsync("  Matheus@Exemplo.COM ", Senha, CancellationToken.None);

        Assert.NotNull(token);
    }

    [Fact]
    public async Task Senha_errada_nao_entra()
    {
        var token = await CriarCasoDeUso().ExecutarAsync(Email, "senha-errada", CancellationToken.None);

        Assert.Null(token);
    }

    [Fact]
    public async Task Email_inexistente_nao_entra_mas_calcula_um_hash()
    {
        var hasher = new HasherFalso();

        var token = await CriarCasoDeUso(hasher: hasher).ExecutarAsync("outro@exemplo.com", Senha, CancellationToken.None);

        Assert.Null(token);
        Assert.True(hasher.Verificacoes > 0);
    }

    [Fact]
    public async Task Usuario_sem_senha_nao_entra()
    {
        var semSenha = new Usuario { Id = 1, Nome = "Matheus Sales", Email = Email, SenhaHash = null, Papel = PapelUsuario.Admin };

        var token = await CriarCasoDeUso(usuario: semSenha).ExecutarAsync(Email, Senha, CancellationToken.None);

        Assert.Null(token);
    }

    [Fact]
    public async Task Email_ou_senha_vazios_nao_entram()
    {
        var casoDeUso = CriarCasoDeUso();

        Assert.Null(await casoDeUso.ExecutarAsync("", Senha, CancellationToken.None));
        Assert.Null(await casoDeUso.ExecutarAsync(Email, "   ", CancellationToken.None));
    }

    private static Entrar CriarCasoDeUso(Usuario? usuario = null, HasherFalso? hasher = null)
    {
        hasher ??= new HasherFalso();
        usuario ??= new Usuario
        {
            Id = 1,
            Nome = "Matheus Sales",
            Email = Email,
            SenhaHash = hasher.Gerar(Senha),
            Papel = PapelUsuario.Admin,
        };

        return new Entrar(new UsuariosFalsos(usuario), hasher, new GeradorFalso());
    }

    private class UsuariosFalsos(Usuario usuario) : IUsuarioRepositorio
    {
        public Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken ct) =>
            Task.FromResult(usuario.Email == email ? usuario : null);
    }

    private class HasherFalso : IHasherDeSenha
    {
        public int Verificacoes { get; private set; }

        public string Gerar(string senha) => "hash:" + senha;

        public bool Verificar(string hash, string senha)
        {
            Verificacoes++;
            return hash == "hash:" + senha;
        }
    }

    private class GeradorFalso : IGeradorDeToken
    {
        public TokenDto Gerar(Usuario usuario) =>
            new($"token-do-usuario-{usuario.Id}", DateTime.UtcNow.AddHours(8), usuario.Nome, usuario.Papel.ToString());
    }
}
