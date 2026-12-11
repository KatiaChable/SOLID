public abstract class Aprobador
{
    protected Aprobador? _siguiente;

    public Aprobador EstablecerSiguiente(Aprobador siguiente)
    {
        _siguiente = siguiente;
        return siguiente;
    }

    public abstract void Procesar(Gasto gasto);

    protected void Pasar(Gasto gasto)
    {
        if (_siguiente == null)
        {
            Console.WriteLine($"Nadie pudo aprobar \"{gasto.Descripcion}\" por ${gasto.Monto}");
            return;
        }
        _siguiente.Procesar(gasto);
    }
}
