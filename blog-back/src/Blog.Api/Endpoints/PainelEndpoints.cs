using System.Security.Claims;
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

        return app;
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
