public class Lobo extends Enemigo {
    public Lobo(){
        super("Lobo", 100, 50);

    }

    public void atacar() {
        System.out.println("El lobo ataca con un mordisco feroz y te quita: " + this.ataque + " puntos de vida.");
    }
}
