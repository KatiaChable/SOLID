public class Playlist : IColeccion<Cancion>, IEnumerable<Cancion>
{
    private readonly List<Cancion> _canciones = new();

    public void Agregar(Cancion cancion) => _canciones.Add(cancion);

    public IIterador<Cancion> CrearIterador() => new IteradorPlaylist(_canciones, false);
    public IIterador<Cancion> CrearIteradorInverso() => new IteradorPlaylist(_canciones, true);

    public IEnumerator<Cancion> GetEnumerator()
    {
        foreach (Cancion cancion in _canciones)
        {
            yield return cancion;
        }
    }

    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
}
