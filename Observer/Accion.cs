public class Accion : ISujeto
{
    private readonly List<IObservador> _observadores = new();
    private decimal _precio;

    public string Nombre { get; }

    public Accion(string nombre, decimal precioInicial)
    {
        Nombre = nombre;
        _precio = precioInicial;
    }

    public decimal Precio
    {
        get => _precio;
        set
        {
            _precio = value;
            Notificar();
        }
    }

    public void Suscribir(IObservador observador) => _observadores.Add(observador);
    public void Desuscribir(IObservador observador) => _observadores.Remove(observador);

    public void Notificar()
    {
        foreach (IObservador observador in _observadores)
        {
            observador.Actualizar(Nombre, _precio);
        }
    }
}
