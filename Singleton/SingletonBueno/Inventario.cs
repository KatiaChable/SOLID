public class Inventario
{
    private readonly IAlmacen _almacen;
    public Inventario(IAlmacen almacen)
    {
        _almacen = almacen;
    }
    public bool RegistrarProducto(string nombre, double precio, int codigo, int cantidad)
    {
        if(_almacen.BuscarProducto(codigo) == null)
        {
            Producto nuevo = new Producto(nombre, codigo, precio, cantidad);
            _almacen.AgregarProducto(nuevo);
            System.Console.WriteLine($"Producto agregado con exito {nombre} con {cantidad} ");
            return true;
        } return false;
    }
}