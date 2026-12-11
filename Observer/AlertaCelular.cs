public class AlertaCelular : IObservador
{
    private readonly decimal _limite;

    public AlertaCelular(decimal limite)
    {
        _limite = limite;
    }

    public void Actualizar(string nombreAccion, decimal precio)
    {
        if (precio >= _limite)
        {
            Console.WriteLine($"[Celular] {nombreAccion} supero ${_limite}, ahora vale ${precio}");
        }
    }
}
