public class Contexto
{
    private readonly Dictionary<string, int> _variables = new();

    public void Asignar(string nombre, int valor) => _variables[nombre] = valor;

    public int Obtener(string nombre)
    {
        if (!_variables.TryGetValue(nombre, out int valor))
        {
            throw new InvalidOperationException($"La variable {nombre} no existe");
        }
        return valor;
    }
}
