public class Laptop : IElemento
{
    public string Modelo { get; }
    public decimal Precio { get; }

    public Laptop(string modelo, decimal precio)
    {
        Modelo = modelo;
        Precio = precio;
    }

    public void Aceptar(IVisitante visitante) => visitante.Visitar(this);
}
