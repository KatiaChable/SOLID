public class Program
{
    public static void Main()
    {
        CineEnCasaFacade cine = new CineEnCasaFacade(new Proyector(), new Amplificador(), new Luces(), new Reproductor());

        Console.WriteLine("=== Preparando la funcion ===");
        cine.VerPelicula("Coco");

        Console.WriteLine("=== Fin de la funcion ===");
        cine.TerminarPelicula();
    }
}
