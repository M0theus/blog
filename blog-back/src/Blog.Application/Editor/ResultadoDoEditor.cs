namespace Blog.Application.Editor;

public class ResultadoDoEditor<T>
{
    public T? Valor { get; private init; }
    public IReadOnlyDictionary<string, string[]> Erros { get; private init; } = new Dictionary<string, string[]>();
    public bool DeuCerto => Erros.Count == 0;

    public static ResultadoDoEditor<T> Sucesso(T valor) => new() { Valor = valor };

    public static ResultadoDoEditor<T> Falha(Dictionary<string, string[]> erros) => new() { Erros = erros };
}
