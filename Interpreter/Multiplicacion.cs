public class Multiplicacion : IExpresion
{
    private readonly IExpresion _izquierda;
    private readonly IExpresion _derecha;

    public Multiplicacion(IExpresion izquierda, IExpresion derecha)
    {
        _izquierda = izquierda;
        _derecha = derecha;
    }

    public int Interpretar(Contexto contexto) => _izquierda.Interpretar(contexto) * _derecha.Interpretar(contexto);
}
