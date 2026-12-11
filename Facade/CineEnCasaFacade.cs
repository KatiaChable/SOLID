public class CineEnCasaFacade
{
    private readonly Proyector _proyector;
    private readonly Amplificador _amplificador;
    private readonly Luces _luces;
    private readonly Reproductor _reproductor;

    public CineEnCasaFacade(Proyector proyector, Amplificador amplificador, Luces luces, Reproductor reproductor)
    {
        _proyector = proyector;
        _amplificador = amplificador;
        _luces = luces;
        _reproductor = reproductor;
    }

    public void VerPelicula(string pelicula)
    {
        _luces.Atenuar(10);
        _proyector.Encender();
        _proyector.EntradaHdmi();
        _amplificador.Encender();
        _amplificador.SetVolumen(8);
        _reproductor.Encender();
        _reproductor.Reproducir(pelicula);
    }

    public void TerminarPelicula()
    {
        _reproductor.Apagar();
        _amplificador.Apagar();
        _proyector.Apagar();
        _luces.Encender();
    }
}
