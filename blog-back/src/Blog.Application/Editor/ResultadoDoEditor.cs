namespace Blog.Application.Editor;

public class ResultadoDoEditor<T>
{
    public T? Valor { get; private init; }
    public IReadOnlyDictionary<string, string[]> Erros { get; private init; } = new Dictionary<string, string[]>();
    public bool NaoEncontrado { get; private init; }
    public bool Proibido { get; private init; }
    public bool DeuCerto => !NaoEncontrado && !Proibido && Erros.Count == 0;

    public static ResultadoDoEditor<T> Sucesso(T valor) => new() { Valor = valor };

    public static ResultadoDoEditor<T> Falha(Dictionary<string, string[]> erros) => new() { Erros = erros };

    public static ResultadoDoEditor<T> Falha(string campo, string mensagem) =>
        new() { Erros = new Dictionary<string, string[]> { [campo] = [mensagem] } };

    public static ResultadoDoEditor<T> Inexistente() => new() { NaoEncontrado = true };

    public static ResultadoDoEditor<T> SemPermissao() => new() { Proibido = true };
}
