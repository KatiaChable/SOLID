public class Luz
{
    public string Lugar { get; }

    public Luz(string lugar)
    {
        Lugar = lugar;
    }

    public void Encender() => Console.WriteLine($"Luz de {Lugar} encendida");
    public void Apagar() => Console.WriteLine($"Luz de {Lugar} apagada");
}
