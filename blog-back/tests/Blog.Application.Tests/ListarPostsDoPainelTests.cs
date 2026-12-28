using Blog.Application.Painel;
using Blog.Domain.Enums;

namespace Blog.Application.Tests;

public class ListarPostsDoPainelTests
{
    [Fact]
    public async Task Admin_ve_os_posts_de_todos()
    {
        var listagem = new ListagemFalsa();

        await new ListarPostsDoPainel(listagem).ExecutarAsync(new UsuarioAtual(1, PapelUsuario.Admin), CancellationToken.None);

        Assert.True(listagem.FoiChamada);
        Assert.Null(listagem.AutorIdRecebido);
    }

    [Fact]
    public async Task Autor_ve_so_os_proprios_posts()
    {
        var listagem = new ListagemFalsa();

        await new ListarPostsDoPainel(listagem).ExecutarAsync(new UsuarioAtual(7, PapelUsuario.Autor), CancellationToken.None);

        Assert.Equal(7, listagem.AutorIdRecebido);
    }

    [Fact]
    public async Task Devolve_a_lista_da_listagem()
    {
        var listagem = new ListagemFalsa();

        var posts = await new ListarPostsDoPainel(listagem).ExecutarAsync(new UsuarioAtual(1, PapelUsuario.Admin), CancellationToken.None);

        Assert.Equal(new[] { "rascunho-novo" }, posts.Select(p => p.Slug));
    }

    private class ListagemFalsa : IListagemDoPainel
    {
        public bool FoiChamada { get; private set; }
        public int? AutorIdRecebido { get; private set; }

        public Task<IReadOnlyList<PostDoPainelDto>> ListarAsync(int? autorId, CancellationToken ct)
        {
            FoiChamada = true;
            AutorIdRecebido = autorId;

            IReadOnlyList<PostDoPainelDto> posts =
            [
                new(2, "Rascunho novo", "rascunho-novo", "Rascunho", false, "Matheus Sales",
                    new DateTime(2026, 12, 18, 12, 0, 0, DateTimeKind.Utc), null,
                    new DateTime(2026, 12, 18, 12, 0, 0, DateTimeKind.Utc)),
            ];
            return Task.FromResult(posts);
        }
    }
}
