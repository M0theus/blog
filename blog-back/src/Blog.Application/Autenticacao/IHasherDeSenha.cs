namespace Blog.Application.Autenticacao;

public interface IHasherDeSenha
{
    string Gerar(string senha);

    bool Verificar(string hash, string senha);
}
