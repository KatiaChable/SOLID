package main

import "fmt"

func main() {
	fmt.Println("====ENTORNO REAL====")

	pasarelaReal := &AdaptadorMercadoPago{TokenAccess: "token-demo"}
	emisorReal := &AdaptadorTwilio{IdentificadorCuenta: "cuenta-demo"}

	servicioReal := NuevoServicioPago(pasarelaReal, emisorReal)
	_ = servicioReal.ProcesarPago("estudiante@example.org", 150.00)

	fmt.Println("====ENTORNO PRUEBA====")
	pasarelaMock := &SimuladorPasarela{DebeFallar: false}
	emisorMock := &SimuladorEmisor{}

	servicioMock := NuevoServicioPago(pasarelaMock, emisorMock)
	_ = servicioMock.ProcesarPago("pruebas@example.org", 3000.00)
}
