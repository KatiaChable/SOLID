public class Entregado : IEstadoPedido
{
    public string Nombre => "Entregado";

    public void Avanzar(Pedido pedido)
    {
        Console.WriteLine("El pedido ya fue entregado");
    }

    public void Cancelar(Pedido pedido)
    {
        Console.WriteLine("No se puede cancelar un pedido entregado");
    }
}
