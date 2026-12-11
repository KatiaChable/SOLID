public class Program
{
    public static void Main()
    {
        IComponente ram = new Producto("RAM", 80m);
        IComponente cpu = new Producto("CPU", 220m);
        IComponente mouse = new Producto("Mouse", 25m);
        IComponente keyboard = new Producto("Teclado inalámbrico", 30m);
        IComponente cableHDMI = new Producto("Cable HDMI", 10m);

        Box pcBox = new Box("PC Box");
        Box peripherals = new Box("Perifericos");
        Box mainOrder = new Box("Caja Principal");

        peripherals.Add(mouse);
        peripherals.Add(keyboard);
        
        pcBox.Add(ram);
        pcBox.Add(cpu);

        mainOrder.Add(cableHDMI);
        mainOrder.Add(peripherals);
        mainOrder.Add(pcBox);

        System.Console.WriteLine("Calculo de cajas individuales:");
        System.Console.WriteLine($"Precio de la caja de PC: {pcBox.CalculatePrice()}");
        System.Console.WriteLine($"Precio de la caja de Perifericos: {peripherals.CalculatePrice()}");

        System.Console.WriteLine("\nCalculo de la caja principal:");
        System.Console.WriteLine($"Precio de la caja principal: {mainOrder.CalculatePrice()}");
    }
}