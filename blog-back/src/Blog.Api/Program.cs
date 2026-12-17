using Blog.Api.Endpoints;
using Blog.Application.Autenticacao;
using Blog.Application.Leituras;
using Blog.Application.Posts;
using Blog.Application.Temas;
using Blog.Infrastructure;
using Blog.Infrastructure.Data;
using Blog.Infrastructure.Data.Seed;
using Blog.Infrastructure.Seguranca;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("ConnectionStrings");

var contaDoAutor = new ContaDoAutor(
    builder.Configuration["Autor:Email"],
    builder.Configuration["Autor:Senha"]);

var configuracaoJwt = builder.Configuration.GetSection("Jwt").Get<ConfiguracaoJwt>() ?? new ConfiguracaoJwt();

if (!EF.IsDesignTime)
    configuracaoJwt.Validar();

builder.Services.AddInfrastructure(connectionString, contaDoAutor, configuracaoJwt);
builder.Services.AddScoped<Entrar>();
builder.Services.AddScoped<ObterPostPorSlug>();
builder.Services.AddScoped<ListarPostsRecentes>();
builder.Services.AddScoped<ObterDestaque>();
builder.Services.AddScoped<RegistrarLeitura>();
builder.Services.AddScoped<ListarTemas>();
builder.Services.AddHealthChecks().AddDbContextCheck<BlogDbContext>(
    customTestQuery: async (db, ct) =>
    {
        await db.Database.ExecuteSqlRawAsync("SELECT 1", ct);
        return true;
    });

builder.Services.AddRateLimiter(opcoes =>
{
    opcoes.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    opcoes.AddFixedWindowLimiter(AutenticacaoEndpoints.LimiteDoLogin, janela =>
    {
        janela.PermitLimit = 5;
        janela.Window = TimeSpan.FromMinutes(1);
        janela.QueueLimit = 0;
    });
});

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseRateLimiter();

app.UseAuthorization();

app.MapControllers();
app.MapAutenticacaoEndpoints();
app.MapPostEndpoints();
app.MapTemaEndpoints();
app.MapHealthChecks("/health");

app.Run();
