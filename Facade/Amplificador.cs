public class Amplificador
{
    public void Encender() => Console.WriteLine("Amplificador encendido");
    public void Apagar() => Console.WriteLine("Amplificador apagado");
    public void SetVolumen(int nivel) => Console.WriteLine($"Volumen en {nivel}");
}
