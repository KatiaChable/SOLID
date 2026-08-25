class Mago : Personaje, IHabilidadEspecial
{
    public Mago (string nombre) : base(nombre)
    {
    }
    public override void Ataque(Personaje objetivo)
    {
        System.Console.WriteLine($"{nombre} lanza una bola de fuego a {objetivo.nombre} causando 15 de daño.");
        objetivo.RecibirDano(15);
    }
    public void UsarHabilidadEspecial()
    {
        puntosVida += 30;
        if (puntosVida > 100) puntosVida = 100;
        System.Console.WriteLine($"{nombre} regeneró 30 puntos de vida, su vida actual es {puntosVida}");
    }
}