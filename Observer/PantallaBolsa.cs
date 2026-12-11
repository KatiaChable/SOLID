public class PantallaBolsa : IObservador
{
    public void Actualizar(string nombreAccion, decimal precio)
    {
        Console.WriteLine($"[Pantalla] {nombreAccion} cotiza en ${precio}");
    }
}
