public class Program
{
    public static void Main()
    {
        Analizador analizador = new Analizador();
        Contexto contexto = new Contexto();
        contexto.Asignar("x", 10);
        contexto.Asignar("y", 4);

        string[] expresiones =
        {
            "5 3 +",
            "5 3 + 2 -",
            "x y -",
            "x y * 2 +"
        };

        foreach (string texto in expresiones)
        {
            IExpresion arbol = analizador.Analizar(texto);
            Console.WriteLine($"{texto} = {arbol.Interpretar(contexto)}");
        }

        IExpresion manual = new Resta(new Suma(new Numero(5), new Numero(3)), new Numero(2));
        Console.WriteLine($"(5 + 3) - 2 = {manual.Interpretar(contexto)}");
    }
}
