public class Fruta : IElemento
{
    public string Nombre { get; }
    public decimal PrecioKg { get; }
    public decimal Kilos { get; }

    public Fruta(string nombre, decimal precioKg, decimal kilos)
    {
        Nombre = nombre;
        PrecioKg = precioKg;
        Kilos = kilos;
    }

    public void Aceptar(IVisitante visitante) => visitante.Visitar(this);
}
