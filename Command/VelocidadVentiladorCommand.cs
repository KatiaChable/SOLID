public class VelocidadVentiladorCommand : ICommand
{
    private readonly Ventilador _ventilador;
    private readonly int _nueva;
    private int _anterior;

    public VelocidadVentiladorCommand(Ventilador ventilador, int nueva)
    {
        _ventilador = ventilador;
        _nueva = nueva;
    }

    public void Ejecutar()
    {
        _anterior = _ventilador.Velocidad;
        _ventilador.Establecer(_nueva);
    }

    public void Deshacer() => _ventilador.Establecer(_anterior);
}
