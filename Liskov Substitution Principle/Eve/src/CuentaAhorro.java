public class CuentaAhorro  extends CuentaBancaria {
    private double tasaInteres;
    public CuentaAhorro(String numeroCuenta, double SaldoInicial){
        super(numeroCuenta, SaldoInicial);
        this.tasaInteres = 0.05;
    }
    public double calcularIntereses(){
        return saldo * tasaInteres;
    }

    public void pagarDeuda(){
        throw new IllegalArgumentException("No hay deuda que pagar");
    }
}

