using Blog.Application.Leituras;
using Blog.Application.Posts;
using Blog.Application.Temas;
using Blog.Infrastructure.Data;
using Blog.Infrastructure.Data.Seed;
using Blog.Infrastructure.Repositorios;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Blog.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<BlogDbContext>(options =>
            options.UseNpgsql(connectionString)
                   .UseSnakeCaseNamingConvention()
                   // Dados iniciais: rodam junto com o "dotnet ef database update"
                   .UseSeeding((contexto, _) => DadosIniciais.Aplicar(contexto))
                   .UseAsyncSeeding((contexto, _, ct) => DadosIniciais.AplicarAsync(contexto, ct)));

        services.AddScoped<IPostRepositorio, PostRepositorio>();
        services.AddScoped<IListagemDePosts, ListagemDePosts>();
        services.AddScoped<IListagemDeTemas, ListagemDeTemas>();
        services.AddScoped<ILeituraRepositorio, LeituraRepositorio>();

        return services;
    }
}
