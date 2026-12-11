public class VideoProxy : IVideo
{
    private readonly string _archivo;
    private readonly int _edadMinima;
    private readonly int _edadUsuario;
    private VideoReal? _video;

    public VideoProxy(string archivo, int edadMinima, int edadUsuario)
    {
        _archivo = archivo;
        _edadMinima = edadMinima;
        _edadUsuario = edadUsuario;
    }

    public void Reproducir()
    {
        if (_edadUsuario < _edadMinima)
        {
            Console.WriteLine($"Acceso denegado a {_archivo}: requiere {_edadMinima} anios");
            return;
        }

        _video ??= new VideoReal(_archivo);
        Console.WriteLine("Registro: reproduccion autorizada");
        _video.Reproducir();
    }
}
