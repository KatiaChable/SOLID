public class Pedido
{
    private IEstrategiaEnvio _estrategia;

    public decimal PesoKg { get; }
    public decimal DistanciaKm { get; }

    public Pedido(decimal pesoKg, decimal distanciaKm, IEstrategiaEnvio estrategia)
    {
        PesoKg = pesoKg;
        DistanciaKm = distanciaKm;
        _estrategia = estrategia;
    }

    public void CambiarEstrategia(IEstrategiaEnvio estrategia)
    {
        _estrategia = estrategia;
    }

    public void MostrarCosto()
    {
        Console.WriteLine($"Envio {_estrategia.Nombre}: ${_estrategia.Calcular(PesoKg, DistanciaKm):F2}");
    }
}
