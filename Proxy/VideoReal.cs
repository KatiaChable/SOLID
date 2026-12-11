public class VideoReal : IVideo
{
    private readonly string _archivo;

    public VideoReal(string archivo)
    {
        _archivo = archivo;
        Console.WriteLine($"Cargando {_archivo} desde el disco (tarda mucho)");
    }

    public void Reproducir()
    {
        Console.WriteLine($"Reproduciendo {_archivo}");
    }
}
