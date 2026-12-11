public class Program
{
    public static void Main()
    {
        Console.WriteLine("Creando proxies (no se carga nada todavia)");
        IVideo tutorial = new VideoProxy("tutorial_csharp.mp4", 0, 17);
        IVideo pelicula = new VideoProxy("pelicula_terror.mp4", 18, 17);

        Console.WriteLine("--- Primera reproduccion del tutorial ---");
        tutorial.Reproducir();

        Console.WriteLine("--- Segunda reproduccion del tutorial ---");
        tutorial.Reproducir();

        Console.WriteLine("--- Pelicula restringida ---");
        pelicula.Reproducir();
    }
}
