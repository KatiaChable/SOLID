public class Program
{
    public static void Main()
    {
        Playlist playlist = new Playlist();
        playlist.Agregar(new Cancion("Cancion A", "Artista 1"));
        playlist.Agregar(new Cancion("Cancion B", "Artista 2"));
        playlist.Agregar(new Cancion("Cancion C", "Artista 3"));

        Console.WriteLine("=== Iterador propio, en orden ===");
        IIterador<Cancion> iterador = playlist.CrearIterador();
        while (iterador.HaySiguiente())
        {
            Console.WriteLine(iterador.Siguiente());
        }

        Console.WriteLine("=== Iterador propio, al reves ===");
        IIterador<Cancion> inverso = playlist.CrearIteradorInverso();
        while (inverso.HaySiguiente())
        {
            Console.WriteLine(inverso.Siguiente());
        }

        Console.WriteLine("=== foreach (IEnumerable de C#) ===");
        foreach (Cancion cancion in playlist)
        {
            Console.WriteLine(cancion);
        }
    }
}
