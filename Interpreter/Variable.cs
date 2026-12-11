public class Variable : IExpresion
{
    private readonly string _nombre;

    public Variable(string nombre)
    {
        _nombre = nombre;
    }

    public int Interpretar(Contexto contexto) => contexto.Obtener(_nombre);
}
