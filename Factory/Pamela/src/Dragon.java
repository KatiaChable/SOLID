public class Dragon extends Enemigo {
    public Dragon(){
        super("Dragon", 1000, 300);
    }

    public void atacar() {
        System.out.println("El dragon ataca con un aliento de fuego y te quita: " + this.ataque + "  de vida.");
    }
    
}
