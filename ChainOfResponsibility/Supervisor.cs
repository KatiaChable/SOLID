public class Supervisor : Aprobador
{
    public override void Procesar(Gasto gasto)
    {
        if (gasto.Monto <= 1000m)
        {
            Console.WriteLine($"Supervisor aprueba \"{gasto.Descripcion}\" por ${gasto.Monto}");
            return;
        }
        Pasar(gasto);
    }
}
