using System.Security.Claims;
using Blog.Application.Editor;
using Blog.Application.Painel;
using Blog.Domain.Enums;

namespace Blog.Api.Endpoints;

public static class PainelEndpoints
{
    public static IEndpointRouteBuilder MapPainelEndpoints(this IEndpointRouteBuilder app)
    {
        var painel = app.MapGroup("/painel").RequireAuthorization();

        painel.MapGet("/posts", async (ClaimsPrincipal usuario, ListarPostsDoPainel casoDeUso, CancellationToken ct) =>
        {
            var atual = LerUsuario(usuario);
            if (atual is null) return Results.Unauthorized();

            return Results.Ok(await casoDeUso.ExecutarAsync(atual, ct));
        });

        painel.MapPost("/posts", async (NovoPostDto pedido, ClaimsPrincipal usuario, CriarRascunho casoDeUso, CancellationToken ct) =>
        {
            var atual = LerUsuario(usuario);
            if (atual is null) return Results.Unauthorized();

            var resultado = await casoDeUso.ExecutarAsync(atual.Id, pedido, ct);
            if (!resultado.DeuCerto)
                return Results.ValidationProblem(resultado.Erros.ToDictionary());

            var criado = resultado.Valor!;
            return Results.Created($"/painel/posts/{criado.Id}", criado);
        });

        painel.MapGet("/posts/{id:int}", async (int id, ClaimsPrincipal usuario, ObterPostParaEditar casoDeUso, CancellationToken ct) =>
        {
            var atual = LerUsuario(usuario);
            if (atual is null) return Results.Unauthorized();

            var post = await casoDeUso.ExecutarAsync(atual, id, ct);
            return post is null ? Results.NotFound() : Results.Ok(post);
        });

        painel.MapPut("/posts/{id:int}", async (int id, NovoPostDto pedido, ClaimsPrincipal usuario, SalvarPost casoDeUso, CancellationToken ct) =>
        {
            var atual = LerUsuario(usuario);
            if (atual is null) return Results.Unauthorized();

            return Responder(await casoDeUso.ExecutarAsync(atual, id, pedido, ct));
        });

        painel.MapPost("/posts/{id:int}/publicar", async (int id, ClaimsPrincipal usuario, PublicarPost casoDeUso, CancellationToken ct) =>
        {
            var atual = LerUsuario(usuario);
            if (atual is null) return Results.Unauthorized();

            return Responder(await casoDeUso.ExecutarAsync(atual, id, ct));
        });

        painel.MapPost("/posts/{id:int}/despublicar", async (int id, ClaimsPrincipal usuario, DespublicarPost casoDeUso, CancellationToken ct) =>
        {
            var atual = LerUsuario(usuario);
            if (atual is null) return Results.Unauthorized();

            return Responder(await casoDeUso.ExecutarAsync(atual, id, ct));
        });

        painel.MapPost("/posts/{id:int}/destaque", async (int id, ClaimsPrincipal usuario, DestacarPost casoDeUso, CancellationToken ct) =>
        {
            var atual = LerUsuario(usuario);
            if (atual is null) return Results.Unauthorized();

            return Responder(await casoDeUso.ExecutarAsync(atual, id, ct));
        });

        painel.MapDelete("/posts/{id:int}", async (int id, ClaimsPrincipal usuario, ExcluirPost casoDeUso, CancellationToken ct) =>
        {
            var atual = LerUsuario(usuario);
            if (atual is null) return Results.Unauthorized();

            return Responder(await casoDeUso.ExecutarAsync(atual, id, ct));
        });

        painel.MapGet("/temas", async (IEditorDePosts editor, CancellationToken ct) =>
            Results.Ok(await editor.ListarTemasAsync(ct)));

        return app;
    }

    private static IResult Responder<T>(ResultadoDoEditor<T> resultado)
    {
        if (resultado.NaoEncontrado) return Results.NotFound();
        if (resultado.Proibido) return Results.Forbid();
        if (!resultado.DeuCerto) return Results.ValidationProblem(resultado.Erros.ToDictionary());

        return Results.Ok(resultado.Valor);
    }

    private static UsuarioAtual? LerUsuario(ClaimsPrincipal usuario)
    {
        var id = usuario.FindFirstValue("sub");
        var papel = usuario.FindFirstValue("role");

        if (!int.TryParse(id, out var idNumerico)) return null;
        if (!Enum.TryParse<PapelUsuario>(papel, ignoreCase: false, out var papelValido)) return null;
        if (papelValido.ToString() != papel) return null;

        return new UsuarioAtual(idNumerico, papelValido);
    }
}
