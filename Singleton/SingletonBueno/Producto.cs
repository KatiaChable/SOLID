public class Producto
{
    public string Nombre { get; }
    public int Codigo { get; }
    public double Precio { get; }
    public int Cantidad { get; set; }

    public Producto(string nombre, int codigo, double precio, int cantidad)
    {
        Nombre = nombre;
        Codigo = codigo;
        Precio = precio;
        Cantidad = cantidad;
    }
}