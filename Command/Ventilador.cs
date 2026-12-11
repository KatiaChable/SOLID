public class Ventilador
{
    public int Velocidad { get; private set; }

    public void Establecer(int velocidad)
    {
        Velocidad = velocidad;
        Console.WriteLine($"Ventilador en velocidad {Velocidad}");
    }
}
