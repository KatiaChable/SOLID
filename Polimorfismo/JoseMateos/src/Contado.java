public class Contado implements MetodoPago{
    private boolean EstadoBilletes;

    public Contado (){
        this.EstadoBilletes = EstadoBilletes;
    }

    @Override
    public boolean validar(){
        if(EstadoBilletes == true){
            return true;
        } else {
            return false;
        }
    }

    @Override
    public void pagar(double monto){
        System.out.println("El billete está en buen estado y se pago de forma correcta");
    }
}
