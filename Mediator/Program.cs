public class Program
{
    public static void Main()
    {
        SalaChat sala = new SalaChat();

        Participante ana = new Participante("Ana", sala);
        Participante luis = new Participante("Luis", sala);
        Participante marta = new Participante("Marta", sala);

        ana.Enviar("Estudiamos patrones hoy?");
        luis.EnviarPrivado("Ana", "Yo llevo las notas");
        marta.EnviarPrivado("Pedro", "Hola");
    }
}
