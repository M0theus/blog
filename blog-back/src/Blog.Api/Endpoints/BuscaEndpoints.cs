using Blog.Application.Busca;

namespace Blog.Api.Endpoints;

public static class BuscaEndpoints
{
    public static IEndpointRouteBuilder MapBuscaEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/busca", async (string? q, string? tema, BuscarPosts casoDeUso, CancellationToken ct) =>
            Results.Ok(await casoDeUso.ExecutarAsync(q, tema, ct)));

        return app;
    }
}
