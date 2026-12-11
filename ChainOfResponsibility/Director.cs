public class Director : Aprobador
{
    public override void Procesar(Gasto gasto)
    {
        if (gasto.Monto <= 50000m)
        {
            Console.WriteLine($"Director aprueba \"{gasto.Descripcion}\" por ${gasto.Monto}");
            return;
        }
        Pasar(gasto);
    }
}
