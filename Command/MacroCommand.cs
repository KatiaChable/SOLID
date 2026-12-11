public class MacroCommand : ICommand
{
    private readonly List<ICommand> _comandos;

    public MacroCommand(params ICommand[] comandos)
    {
        _comandos = comandos.ToList();
    }

    public void Ejecutar()
    {
        foreach (ICommand comando in _comandos)
        {
            comando.Ejecutar();
        }
    }

    public void Deshacer()
    {
        for (int i = _comandos.Count - 1; i >= 0; i--)
        {
            _comandos[i].Deshacer();
        }
    }
}
