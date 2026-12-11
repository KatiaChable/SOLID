public class Program
{
    public static void Main()
    {
        Aprobador cadena = new Supervisor();
        cadena.EstablecerSiguiente(new Gerente()).EstablecerSiguiente(new Director());

        cadena.Procesar(new Gasto("Material de oficina", 800m));
        cadena.Procesar(new Gasto("Laptops para el equipo", 8500m));
        cadena.Procesar(new Gasto("Servidor nuevo", 42000m));
        cadena.Procesar(new Gasto("Remodelacion del edificio", 300000m));
    }
}
