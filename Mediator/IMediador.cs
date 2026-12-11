public interface IMediador
{
    void Registrar(Participante participante);
    void Enviar(string mensaje, Participante emisor);
    void EnviarPrivado(string mensaje, Participante emisor, string destinatario);
}
