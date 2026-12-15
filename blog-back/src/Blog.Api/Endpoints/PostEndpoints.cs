using Blog.Application.Leituras;
using Blog.Application.Posts;

namespace Blog.Api.Endpoints;

public static class PostEndpoints
{
    public static IEndpointRouteBuilder MapPostEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/posts", async (int? limite, ListarPostsRecentes casoDeUso, CancellationToken ct) =>
            Results.Ok(await casoDeUso.ExecutarAsync(limite, ct)));

        app.MapGet("/posts/destaque", async (ObterDestaque casoDeUso, CancellationToken ct) =>
        {
            var destaque = await casoDeUso.ExecutarAsync(ct);
            return destaque is null ? Results.NotFound() : Results.Ok(destaque);
        });

        app.MapGet("/posts/{slug}", async (string slug, ObterPostPorSlug casoDeUso, CancellationToken ct) =>
        {
            var post = await casoDeUso.ExecutarAsync(slug, ct);
            return post is null ? Results.NotFound() : Results.Ok(post);
        });

        app.MapPost("/posts/{slug}/leituras", async (string slug, RegistrarLeitura casoDeUso, CancellationToken ct) =>
        {
            var registrada = await casoDeUso.ExecutarAsync(slug, ct);
            return registrada ? Results.NoContent() : Results.NotFound();
        });

        return app;
    }
}
