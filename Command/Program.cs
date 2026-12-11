public class Program
{
    public static void Main()
    {
        Luz sala = new Luz("la sala");
        Luz cocina = new Luz("la cocina");
        Ventilador ventilador = new Ventilador();
        ControlRemoto control = new ControlRemoto();

        control.Presionar(new EncenderLuzCommand(sala));
        control.Presionar(new VelocidadVentiladorCommand(ventilador, 2));
        control.Presionar(new VelocidadVentiladorCommand(ventilador, 3));
        control.Presionar(new MacroCommand(new EncenderLuzCommand(cocina), new VelocidadVentiladorCommand(ventilador, 1)));

        Console.WriteLine("--- Deshaciendo ---");
        control.Deshacer();
        control.Deshacer();
        control.Deshacer();
        control.Deshacer();
        control.Deshacer();
    }
}
