Guerrero guerrero1 = new Guerrero("Justin");
Mago mago1 = new Mago("Cristopher");

System.Console.WriteLine("Duelo");
System.Console.WriteLine($"{mago1.nombre} vs {guerrero1.nombre}");

while (mago1.estadoVida && guerrero1.estadoVida)
{
    System.Console.WriteLine("1. Guerrero ataca a Mago");
    System.Console.WriteLine("2. Mago ataca a Guerrero");
    System.Console.WriteLine("3. Mago usa su habilidad especial");
    System.Console.WriteLine("Elija una opcion:");
    
    string? opcion = Console.ReadLine();
    switch (opcion)
    {
        case "1":
            guerrero1.Ataque(mago1);
        break;
        case "2":
            mago1.Ataque(guerrero1);
        break;
        case "3":
            mago1.UsarHabilidadEspecial();
        break;
        default:
            System.Console.WriteLine("Opcion invalida");
            break;
    }
    
    if (mago1.estadoVida)
    {
        System.Console.WriteLine("Gana mago");
    }
    else
    {
        System.Console.WriteLine("Gana guerrero");
  Console.WriteLine("Hello, World!");
    }
}