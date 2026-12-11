public class Program
{
    public static void Main()
    {
        Accion accion = new Accion("ACME", 100m);
        PantallaBolsa pantalla = new PantallaBolsa();
        AlertaCelular alerta = new AlertaCelular(120m);

        accion.Suscribir(pantalla);
        accion.Suscribir(alerta);

        Console.WriteLine("--- Cambio 1 ---");
        accion.Precio = 110m;

        Console.WriteLine("--- Cambio 2 ---");
        accion.Precio = 125m;

        accion.Desuscribir(pantalla);

        Console.WriteLine("--- Cambio 3 (la pantalla ya no esta suscrita) ---");
        accion.Precio = 130m;
    }
}
