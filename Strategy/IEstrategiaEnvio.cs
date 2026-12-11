public interface IEstrategiaEnvio
{
    string Nombre { get; }
    decimal Calcular(decimal pesoKg, decimal distanciaKm);
}
