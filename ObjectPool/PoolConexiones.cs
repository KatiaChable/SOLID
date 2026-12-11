public class PoolConexiones
{
    private readonly Stack<Conexion> _disponibles = new();
    private readonly HashSet<Conexion> _enUso = new();
    private readonly int _maximo;
    private int _creadas;

    public PoolConexiones(int maximo)
    {
        _maximo = maximo;
    }

    public Conexion Obtener()
    {
        Conexion conexion;
        if (_disponibles.Count > 0)
        {
            conexion = _disponibles.Pop();
        }
        else if (_creadas < _maximo)
        {
            conexion = new Conexion(++_creadas);
        }
        else
        {
            throw new InvalidOperationException("No hay conexiones disponibles en el pool");
        }
        _enUso.Add(conexion);
        return conexion;
    }

    public void Liberar(Conexion conexion)
    {
        if (!_enUso.Remove(conexion))
        {
            return;
        }
        conexion.Reiniciar();
        _disponibles.Push(conexion);
    }

    public int Disponibles => _disponibles.Count;
    public int EnUso => _enUso.Count;
}
