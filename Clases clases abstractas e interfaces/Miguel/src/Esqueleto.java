public class Esqueleto extends MobHostil {
    public Esqueleto() {
        super("Esqueleto", 15);
    }

    @Override
    public void atacar() {
        System.out.println("El Esqueleto dispara una flecha hacia ti");
    }
}
