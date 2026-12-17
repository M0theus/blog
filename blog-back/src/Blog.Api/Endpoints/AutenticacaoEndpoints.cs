using Blog.Application.Autenticacao;

namespace Blog.Api.Endpoints;

public static class AutenticacaoEndpoints
{
    public const string LimiteDoLogin = "login";

    public static IEndpointRouteBuilder MapAutenticacaoEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/login", async (LoginDto pedido, Entrar casoDeUso, CancellationToken ct) =>
        {
            var token = await casoDeUso.ExecutarAsync(pedido.Email, pedido.Senha, ct);
            return token is null ? Results.Unauthorized() : Results.Ok(token);
        })
        .RequireRateLimiting(LimiteDoLogin);

        return app;
    }
}
