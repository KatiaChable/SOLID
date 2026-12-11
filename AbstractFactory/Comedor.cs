public class Comedor
{
    private readonly ISilla _silla;
    private readonly IMesa _mesa;

    public Comedor(IFabricaMuebles fabrica)
    {
        _silla = fabrica.CrearSilla();
        _mesa = fabrica.CrearMesa();
    }

    public void Usar(string platillo)
    {
        _silla.Sentarse();
        _mesa.Servir(platillo);
    }
}
