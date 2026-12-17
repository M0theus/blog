using System.Security.Claims;
using System.Text;
using Blog.Application.Autenticacao;
using Blog.Domain.Entidades;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Blog.Infrastructure.Seguranca;

public class GeradorDeTokenJwt(ConfiguracaoJwt configuracao) : IGeradorDeToken
{
    public TokenDto Gerar(Usuario usuario)
    {
        var expiraEm = DateTime.UtcNow.AddHours(configuracao.DuracaoEmHoras);
        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuracao.Chave));

        var descritor = new SecurityTokenDescriptor
        {
            Issuer = configuracao.Emissor,
            Audience = configuracao.Publico,
            Expires = expiraEm,
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Name, usuario.Nome),
                new Claim("role", usuario.Papel.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            }),
            SigningCredentials = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256),
        };

        var token = new JsonWebTokenHandler().CreateToken(descritor);
        return new TokenDto(token, expiraEm, usuario.Nome, usuario.Papel.ToString());
    }
}
