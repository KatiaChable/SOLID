public class Cancion
{
    public string Titulo { get; }
    public string Artista { get; }

    public Cancion(string titulo, string artista)
    {
        Titulo = titulo;
        Artista = artista;
    }

    public override string ToString() => $"{Titulo} - {Artista}";
}
