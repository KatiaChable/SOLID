public interface IEstadoPedido
{
    string Nombre { get; }
    void Avanzar(Pedido pedido);
    void Cancelar(Pedido pedido);
}
