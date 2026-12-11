public class Gasto
{
    public string Descripcion { get; }
    public decimal Monto { get; }

    public Gasto(string descripcion, decimal monto)
    {
        Descripcion = descripcion;
        Monto = monto;
    }
}
