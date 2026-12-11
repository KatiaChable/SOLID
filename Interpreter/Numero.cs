public class Numero : IExpresion
{
    private readonly int _valor;

    public Numero(int valor)
    {
        _valor = valor;
    }

    public int Interpretar(Contexto contexto) => _valor;
}
