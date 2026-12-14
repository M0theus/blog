using Blog.Infrastructure.Data;
using Blog.Infrastructure.Data.Seed;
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

        return services;
    }
}
