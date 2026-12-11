public class EnvioExpress : IEstrategiaEnvio
{
    public string Nombre => "Express";
    public decimal Calcular(decimal pesoKg, decimal distanciaKm) => 80m + pesoKg * 12m + distanciaKm * 0.3m;
}
