public class FabricaVictoriana : IFabricaMuebles
{
    public ISilla CrearSilla() => new SillaVictoriana();
    public IMesa CrearMesa() => new MesaVictoriana();
}
