using Blog.Application.Leituras;
using Blog.Application.Posts;

namespace Blog.Api.Endpoints;

public static class PostEndpoints
{
    public static IEndpointRouteBuilder MapPostEndpoints(this IEndpointRouteBuilder app)
    {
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
