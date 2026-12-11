public class Reproductor
{
    public void Encender() => Console.WriteLine("Reproductor encendido");
    public void Apagar() => Console.WriteLine("Reproductor apagado");
    public void Reproducir(string pelicula) => Console.WriteLine($"Reproduciendo {pelicula}");
}
