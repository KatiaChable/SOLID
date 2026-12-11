public class Program
{
    public static void Main()
    {
        Console.WriteLine("=== Estilo moderno ===");
        Comedor moderno = new Comedor(new FabricaModerna());
        moderno.Usar("tacos");

        Console.WriteLine("=== Estilo victoriano ===");
        Comedor victoriano = new Comedor(new FabricaVictoriana());
        victoriano.Usar("sopa de fideo");

        Console.WriteLine("=== Estilo elegido en ejecucion ===");
        string estilo = "moderno";
        IFabricaMuebles fabrica = estilo == "moderno" ? new FabricaModerna() : new FabricaVictoriana();
        new Comedor(fabrica).Usar("pozole");
    }
}
