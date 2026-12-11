public class EncenderLuzCommand : ICommand
{
    private readonly Luz _luz;

    public EncenderLuzCommand(Luz luz)
    {
        _luz = luz;
    }

    public void Ejecutar() => _luz.Encender();
    public void Deshacer() => _luz.Apagar();
}
