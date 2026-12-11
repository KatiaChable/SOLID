public class SalaChat : IMediador
{
    private readonly List<Participante> _participantes = new();

    public void Registrar(Participante participante)
    {
        _participantes.Add(participante);
        Console.WriteLine($"{participante.Nombre} entro a la sala");
    }

    public void Enviar(string mensaje, Participante emisor)
    {
        foreach (Participante participante in _participantes)
        {
            if (participante != emisor)
            {
                participante.Recibir(mensaje, emisor.Nombre);
            }
        }
    }

    public void EnviarPrivado(string mensaje, Participante emisor, string destinatario)
    {
        Participante? receptor = _participantes.FirstOrDefault(p => p.Nombre == destinatario);
        if (receptor == null)
        {
            Console.WriteLine($"    {destinatario} no esta en la sala");
            return;
        }
        receptor.Recibir(mensaje, emisor.Nombre);
    }
}
