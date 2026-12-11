public class CalculadoraImpuestos : IVisitante
{
    public decimal Total { get; private set; }

    public void Visitar(Libro libro)
    {
        Console.WriteLine($"{libro.Titulo}: libro sin IVA");
    }

    public void Visitar(Fruta fruta)
    {
        Console.WriteLine($"{fruta.Nombre}: alimento sin IVA");
    }

    public void Visitar(Laptop laptop)
    {
        decimal iva = laptop.Precio * 0.16m;
        Total += iva;
        Console.WriteLine($"{laptop.Modelo}: IVA de ${iva}");
    }
}
