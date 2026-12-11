public class Cancelado : IEstadoPedido
{
    public string Nombre => "Cancelado";

    public void Avanzar(Pedido pedido)
    {
        Console.WriteLine("El pedido esta cancelado, no puede avanzar");
    }

    public void Cancelar(Pedido pedido)
    {
        Console.WriteLine("El pedido ya estaba cancelado");
    }
}
