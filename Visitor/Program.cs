public class Program
{
    public static void Main()
    {
        List<IElemento> carrito = new()
        {
            new Libro("Patrones de diseno", 450m),
            new Fruta("Manzana", 40m, 2.5m),
            new Laptop("Ultrabook 14", 18000m)
        };

        Console.WriteLine("=== Impuestos ===");
        CalculadoraImpuestos impuestos = new CalculadoraImpuestos();
        foreach (IElemento elemento in carrito)
        {
            elemento.Aceptar(impuestos);
        }
        Console.WriteLine($"Total de impuestos: ${impuestos.Total}");

        Console.WriteLine("=== Exportacion ===");
        ExportadorTexto exportador = new ExportadorTexto();
        foreach (IElemento elemento in carrito)
        {
            elemento.Aceptar(exportador);
        }
    }
}
