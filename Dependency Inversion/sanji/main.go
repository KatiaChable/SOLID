package main

import "fmt"

func main() {
	fmt.Println(" ===== Entorno Real =====")

	pasarelaReal := &AdaptadorMercadoPago{TokenAccess: "token-demo"}
	emisorReal := &AdaptadorTwilio{IdentificadorCuenta: "123"}

	servicioReal := NuevoServicioPago(pasarelaReal, emisorReal)
	_ = servicioReal.ProcesarPago("estudiante@example.org", 1500)

	fmt.Println(" ===== Entorno Pruebas =====")

	pasarelaMock := &SimuladorPasarela{DebeFallar: false}
	emisorMock := &SimuladorEmisor{}

	servicioMock := NuevoServicioPago(pasarelaMock)

}
