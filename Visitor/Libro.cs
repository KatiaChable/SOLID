public class Libro : IElemento
{
    public string Titulo { get; }
    public decimal Precio { get; }

    public Libro(string titulo, decimal precio)
    {
        Titulo = titulo;
        Precio = precio;
    }

    public void Aceptar(IVisitante visitante) => visitante.Visitar(this);
}
