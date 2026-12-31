using System.Text;
using Blog.Api.Endpoints;
using Blog.Application.Arquivo;
using Blog.Application.Autenticacao;
using Blog.Application.Busca;
using Blog.Application.Editor;
using Blog.Application.Leituras;
using Blog.Application.Painel;
using Blog.Application.Posts;
using Blog.Application.Temas;
using Blog.Infrastructure;
using Blog.Infrastructure.Data;
using Blog.Infrastructure.Data.Seed;
using Blog.Infrastructure.Seguranca;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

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
builder.Services.AddScoped<ListarPostsDoPainel>();
builder.Services.AddScoped<CriarRascunho>();
builder.Services.AddScoped<ObterPostParaEditar>();
builder.Services.AddScoped<SalvarPost>();
builder.Services.AddScoped<PublicarPost>();
builder.Services.AddScoped<DespublicarPost>();
builder.Services.AddScoped<DestacarPost>();
builder.Services.AddScoped<ExcluirPost>();
builder.Services.AddScoped<ObterPostPorSlug>();
builder.Services.AddScoped<ListarPostsRecentes>();
builder.Services.AddScoped<BuscarPosts>();
builder.Services.AddScoped<MontarArquivo>();
builder.Services.AddScoped<ObterDestaque>();
builder.Services.AddScoped<RegistrarLeitura>();
builder.Services.AddScoped<ListarTemas>();
builder.Services.AddHealthChecks().AddDbContextCheck<BlogDbContext>(
    customTestQuery: async (db, ct) =>
    {
        await db.Database.ExecuteSqlRawAsync("SELECT 1", ct);
        return true;
    });

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opcoes =>
    {
        opcoes.MapInboundClaims = false;
        opcoes.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = configuracaoJwt.Emissor,
            ValidAudience = configuracaoJwt.Publico,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuracaoJwt.Chave)),
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            NameClaimType = "name",
            RoleClaimType = "role",
            ClockSkew = TimeSpan.FromMinutes(1),
        };
    });
builder.Services.AddAuthorization();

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

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapAutenticacaoEndpoints();
app.MapPostEndpoints();
app.MapTemaEndpoints();
app.MapBuscaEndpoints();
app.MapArquivoEndpoints();
app.MapPainelEndpoints();
app.MapHealthChecks("/health");

app.Run();
