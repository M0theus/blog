using Blog.Domain.Entidades;

namespace Blog.Application.Autenticacao;

public interface IGeradorDeToken
{
    TokenDto Gerar(Usuario usuario);
}
