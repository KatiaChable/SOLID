public class EnvioEstandar : IEstrategiaEnvio
{
    public string Nombre => "Estandar";
    public decimal Calcular(decimal pesoKg, decimal distanciaKm) => 30m + pesoKg * 5m + distanciaKm * 0.1m;
}
