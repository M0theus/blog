namespace Blog.Application.Autenticacao;

public record LoginDto(string? Email, string? Senha);

public record TokenDto(string Token, DateTime ExpiraEm, string Nome, string Papel);
