public class Piston implements ActivablePorRedstone{
    @Override
    public void activar(){
        System.out.println("Pistón activado y empuja el bloque");
    }
    @Override
    public void desactivar(){
        System.out.println("Pistón desactivado y retrae el bloque");
    }
}
