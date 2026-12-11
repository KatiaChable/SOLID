public class Pedido
{
    private IEstadoPedido _estado;

    public int Numero { get; }

    public Pedido(int numero)
    {
        Numero = numero;
        _estado = new Pendiente();
    }

    public void CambiarEstado(IEstadoPedido estado)
    {
        _estado = estado;
        Console.WriteLine($"Pedido {Numero} ahora esta: {_estado.Nombre}");
    }

    public void Avanzar() => _estado.Avanzar(this);
    public void Cancelar() => _estado.Cancelar(this);
}
