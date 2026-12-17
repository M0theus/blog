using Blog.Application.Autenticacao;
using Microsoft.AspNetCore.Identity;

namespace Blog.Infrastructure.Seguranca;

public class HasherDeSenha : IHasherDeSenha
{
    private static readonly object Ninguem = new();

    private readonly PasswordHasher<object> hasher = new();

    public string Gerar(string senha) => hasher.HashPassword(Ninguem, senha);

    public bool Verificar(string hash, string senha) =>
        hasher.VerifyHashedPassword(Ninguem, hash, senha) != PasswordVerificationResult.Failed;
}
