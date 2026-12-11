public abstract class BebidaCaliente
{
    public void Preparar()
    {
        HervirAgua();
        Infusionar();
        Servir();
        if (QuiereExtras())
        {
            AgregarExtras();
        }
    }

    private void HervirAgua()
    {
        Console.WriteLine("Hirviendo agua");
    }

    private void Servir()
    {
        Console.WriteLine("Sirviendo en la taza");
    }

    protected abstract void Infusionar();
    protected abstract void AgregarExtras();

    protected virtual bool QuiereExtras() => true;
}
