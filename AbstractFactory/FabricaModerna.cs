public class FabricaModerna : IFabricaMuebles
{
    public ISilla CrearSilla() => new SillaModerna();
    public IMesa CrearMesa() => new MesaModerna();
}
