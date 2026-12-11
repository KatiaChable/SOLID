public class Venta
{
    private readonly IAlmacen _almacen;
    public Venta(IAlmacen almacen)
    {
        _almacen = almacen;
    }
    public bool CobrarProducto(int codigo, int cantidad)
    {
        Producto? venta = _almacen.BuscarProducto(codigo);
        if(venta == null) return false;
        if(cantidad > venta.Cantidad)
        {
            System.Console.WriteLine($"[CAJA]: no hay suficiente {venta.Nombre}, quedan {venta.Cantidad}");
            return false;
        }
        double total = venta.Precio * cantidad;
        venta.Cantidad -= cantidad;
        System.Console.WriteLine($"[CAJA]: venta realiza con exito por el producto {venta.Nombre}, total {total}");
        return true;
    }
}