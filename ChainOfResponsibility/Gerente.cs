public class Gerente : Aprobador
{
    public override void Procesar(Gasto gasto)
    {
        if (gasto.Monto <= 10000m)
        {
            Console.WriteLine($"Gerente aprueba \"{gasto.Descripcion}\" por ${gasto.Monto}");
            return;
        }
        Pasar(gasto);
    }
}
