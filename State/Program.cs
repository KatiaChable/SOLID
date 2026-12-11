public class Program
{
    public static void Main()
    {
        Pedido pedido = new Pedido(101);
        pedido.Avanzar();
        pedido.Cancelar();
        pedido.Avanzar();
        pedido.Avanzar();
        pedido.Cancelar();

        Console.WriteLine("--- Otro pedido ---");
        Pedido otro = new Pedido(102);
        otro.Cancelar();
        otro.Avanzar();
    }
}
