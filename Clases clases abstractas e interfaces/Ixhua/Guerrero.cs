class Guerrero : Personaje
{
    public Guerrero(string nombre) : base(nombre)
    {
    }
    public override void Ataque(Personaje objetivo)
    {
        int dano = 30;
        System.Console.WriteLine($"{nombre} ataca con la espadaa {objetivo.nombre} causando {dano} de daño.");
        objetivo.RecibirDano(dano);
    }
}