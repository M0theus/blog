using Blog.Application.Autenticacao;
using Blog.Application.Busca;
using Blog.Application.Editor;
using Blog.Application.Leituras;
using Blog.Application.Painel;
using Blog.Application.Posts;
using Blog.Application.Temas;
using Blog.Infrastructure.Data;
using Blog.Infrastructure.Data.Seed;
using Blog.Infrastructure.Repositorios;
using Blog.Infrastructure.Seguranca;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Blog.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString,
        ContaDoAutor contaDoAutor,
        ConfiguracaoJwt configuracaoJwt)
    {
        services.AddDbContext<BlogDbContext>(options =>
            options.UseNpgsql(connectionString)
                   .UseSnakeCaseNamingConvention()
                   // Dados iniciais: rodam junto com o "dotnet ef database update"
                   .UseSeeding((contexto, _) => DadosIniciais.Aplicar(contexto, contaDoAutor))
                   .UseAsyncSeeding((contexto, _, ct) => DadosIniciais.AplicarAsync(contexto, contaDoAutor, ct)));

        services.AddScoped<IPostRepositorio, PostRepositorio>();
        services.AddScoped<IListagemDePosts, ListagemDePosts>();
        services.AddScoped<IListagemDeTemas, ListagemDeTemas>();
        services.AddScoped<ILeituraRepositorio, LeituraRepositorio>();
        services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
        services.AddScoped<IListagemDoPainel, ListagemDoPainel>();
        services.AddScoped<IEditorDePosts, EditorDePosts>();
        services.AddScoped<IBuscaDePosts, BuscaDePosts>();

        services.AddSingleton(configuracaoJwt);
        services.AddSingleton<IHasherDeSenha, HasherDeSenha>();
        services.AddSingleton<IGeradorDeToken, GeradorDeTokenJwt>();

        return services;
    }
}
