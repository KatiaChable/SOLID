public class Enviado : IEstadoPedido
{
    public string Nombre => "Enviado";

    public void Avanzar(Pedido pedido)
    {
        pedido.CambiarEstado(new Entregado());
    }

    public void Cancelar(Pedido pedido)
    {
        Console.WriteLine("No se puede cancelar, el pedido ya va en camino");
    }
}
