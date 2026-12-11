public class Analizador
{
    public IExpresion Analizar(string expresion)
    {
        Stack<IExpresion> pila = new();

        foreach (string token in expresion.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (token == "+" || token == "-" || token == "*")
            {
                IExpresion derecha = pila.Pop();
                IExpresion izquierda = pila.Pop();
                pila.Push(token switch
                {
                    "+" => new Suma(izquierda, derecha),
                    "-" => new Resta(izquierda, derecha),
                    _ => new Multiplicacion(izquierda, derecha)
                });
            }
            else if (int.TryParse(token, out int numero))
            {
                pila.Push(new Numero(numero));
            }
            else
            {
                pila.Push(new Variable(token));
            }
        }

        return pila.Pop();
    }
}
