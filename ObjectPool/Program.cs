public class Program
{
    public static void Main()
    {
        PoolConexiones pool = new PoolConexiones(2);

        Conexion a = pool.Obtener();
        Conexion b = pool.Obtener();
        a.Ejecutar("SELECT * FROM alumnos");
        b.Ejecutar("SELECT * FROM materias");
        Console.WriteLine($"En uso: {pool.EnUso} | Disponibles: {pool.Disponibles}");

        try
        {
            pool.Obtener();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        pool.Liberar(a);
        Console.WriteLine($"En uso: {pool.EnUso} | Disponibles: {pool.Disponibles}");

        Conexion c = pool.Obtener();
        c.Ejecutar("SELECT * FROM profesores");
        Console.WriteLine($"Se reutilizo la conexion de a: {ReferenceEquals(a, c)}");
    }
}
