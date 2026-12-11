public class Cliente {
    private String nombre;
    private String id;
    private CuentaBancaria cuenta;
    
    public Cliente(String nombre, String id, CuentaBancaria cuenta) {
        this.nombre = nombre;
        this.id = id;
        this.cuenta = cuenta;
    }
    public String getNombre() {
        return nombre;
    }

    public String getId() {
        return id;
    }

    public CuentaBancaria getCuenta() {
        return cuenta;
    }
    public void mostrarinformacion(){
        System.out.println("Nombre: " + nombre);
        System.out.println("ID: " + id);
        System.out.println("Número de cuenta: " + cuenta.getNumeroCuenta());
        System.out.println("Saldo: " + cuenta.consultarSaldo());
    }
}