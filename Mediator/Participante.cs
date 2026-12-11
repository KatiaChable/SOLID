public class Participante
{
    private readonly IMediador _mediador;

    public string Nombre { get; }

    public Participante(string nombre, IMediador mediador)
    {
        Nombre = nombre;
        _mediador = mediador;
        _mediador.Registrar(this);
    }

    public void Enviar(string mensaje)
    {
        Console.WriteLine($"{Nombre} dice: {mensaje}");
        _mediador.Enviar(mensaje, this);
    }

    public void EnviarPrivado(string destinatario, string mensaje)
    {
        Console.WriteLine($"{Nombre} susurra a {destinatario}: {mensaje}");
        _mediador.EnviarPrivado(mensaje, this, destinatario);
    }

    public void Recibir(string mensaje, string de)
    {
        Console.WriteLine($"    {Nombre} recibe de {de}: {mensaje}");
    }
}
