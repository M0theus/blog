using Blog.Application.Temas;

namespace Blog.Api.Endpoints;

public static class TemaEndpoints
{
    public static IEndpointRouteBuilder MapTemaEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/temas", async (ListarTemas casoDeUso, CancellationToken ct) =>
            Results.Ok(await casoDeUso.ExecutarAsync(ct)));

        return app;
    }
}
