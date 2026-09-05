public class App {
    public static void main(String[] args) throws Exception {
        Caja caja = new Caja();

        MetodoPago tarjeta = new Tarjeta("12345678912345678");
        MetodoPago paypal = new Paypal("usuario@gmail.com");
        caja.cobrar(paypal, 1000);
        caja.cobrar(tarjeta, 500);
    }
}
