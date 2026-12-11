public class Program
{
    public static void Main()
    {
        Console.WriteLine("=== Te ===");
        new Te().Preparar();

        Console.WriteLine("=== Cafe con leche ===");
        new Cafe(true).Preparar();

        Console.WriteLine("=== Cafe negro ===");
        new Cafe(false).Preparar();
    }
}
