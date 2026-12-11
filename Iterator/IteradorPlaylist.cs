public class IteradorPlaylist : IIterador<Cancion>
{
    private readonly List<Cancion> _canciones;
    private readonly bool _inverso;
    private int _posicion;

    public IteradorPlaylist(List<Cancion> canciones, bool inverso)
    {
        _canciones = canciones;
        _inverso = inverso;
        _posicion = inverso ? canciones.Count - 1 : 0;
    }

    public bool HaySiguiente() => _inverso ? _posicion >= 0 : _posicion < _canciones.Count;

    public Cancion Siguiente()
    {
        Cancion cancion = _canciones[_posicion];
        _posicion += _inverso ? -1 : 1;
        return cancion;
    }
}
