public class ExportadorTexto : IVisitante
{
    public void Visitar(Libro libro)
    {
        Console.WriteLine($"LIBRO | {libro.Titulo} | ${libro.Precio}");
    }

    public void Visitar(Fruta fruta)
    {
        Console.WriteLine($"FRUTA | {fruta.Nombre} | {fruta.Kilos} kg | ${fruta.PrecioKg * fruta.Kilos}");
    }

    public void Visitar(Laptop laptop)
    {
        Console.WriteLine($"LAPTOP | {laptop.Modelo} | ${laptop.Precio}");
    }
}
