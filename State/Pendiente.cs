public class Pendiente : IEstadoPedido
{
    public string Nombre => "Pendiente";

    public void Avanzar(Pedido pedido)
    {
        pedido.CambiarEstado(new Enviado());
    }

    public void Cancelar(Pedido pedido)
    {
        pedido.CambiarEstado(new Cancelado());
    }
}
