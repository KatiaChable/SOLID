public abstract class Nivel {
    protected String nombre;

    public Nivel(String nombre) {
        this.nombre = nombre;
    }

    public abstract Enemigo crearEnemigo();

    public void jugar(){
        Enemigo enemigo = crearEnemigo();
    }
    
}
