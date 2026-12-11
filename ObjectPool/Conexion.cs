public class Conexion
{
    public int Id { get; }

    public Conexion(int id)
    {
        Id = id;
        Console.WriteLine($"Creando conexion {Id} (costosa)");
    }

    public void Ejecutar(string consulta)
    {
        Console.WriteLine($"Conexion {Id} ejecuta: {consulta}");
    }

    public void Reiniciar()
    {
        Console.WriteLine($"Conexion {Id} reiniciada");
    }
}
