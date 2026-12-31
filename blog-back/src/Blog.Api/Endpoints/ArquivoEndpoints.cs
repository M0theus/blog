using Blog.Application.Arquivo;

namespace Blog.Api.Endpoints;

public static class ArquivoEndpoints
{
    public static IEndpointRouteBuilder MapArquivoEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/arquivo", async (MontarArquivo casoDeUso, CancellationToken ct) =>
            Results.Ok(await casoDeUso.ExecutarAsync(ct)));

        return app;
    }
}
