public class Program
{
    public static void Main()
    {
        Pedido pedido = new Pedido(3m, 120m, new EnvioEstandar());
        pedido.MostrarCosto();

        pedido.CambiarEstrategia(new EnvioExpress());
        pedido.MostrarCosto();

        pedido.CambiarEstrategia(new EnvioRecoger());
        pedido.MostrarCosto();

        List<string> nombres = new() { "Carlos", "Ana", "Beto" };
        nombres.Sort((a, b) => a.Length.CompareTo(b.Length));
        Console.WriteLine(string.Join(", ", nombres));
    }
}
