public class ControlRemoto
{
    private readonly Stack<ICommand> _historial = new();

    public void Presionar(ICommand comando)
    {
        comando.Ejecutar();
        _historial.Push(comando);
    }

    public void Deshacer()
    {
        if (_historial.Count == 0)
        {
            Console.WriteLine("No hay nada que deshacer");
            return;
        }
        _historial.Pop().Deshacer();
    }
}
