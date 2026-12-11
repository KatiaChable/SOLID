public class Cafe : BebidaCaliente
{
    private readonly bool _conLeche;

    public Cafe(bool conLeche)
    {
        _conLeche = conLeche;
    }

    protected override void Infusionar()
    {
        Console.WriteLine("Filtrando el cafe");
    }

    protected override void AgregarExtras()
    {
        Console.WriteLine("Agregando leche y azucar");
    }

    protected override bool QuiereExtras() => _conLeche;
}
