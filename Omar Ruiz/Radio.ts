import { Dispositivo } from './Dispositivo';

export class Radio implements Dispositivo {
    private estaEncendido = false
    private volumenActual = 10

    encender(): void {
        if(this.estaEncendido) {
            console.log('La radio ya está encendida.');
            return
        }
        console.log('Encendiendo la radio...');
        this.estaEncendido = true
    }

    apagar(): void {
        if(!this.estaEncendido) {
            console.log('La radio ya está apagada.');
            return
        }
        console.log('Apagando la radio...');
        this.estaEncendido = false
    }

    cambiarVolumen(volumen: number): void {
        if(this.estaEncendido) {
            this.volumenActual = volumen
            console.log(`El volumen de la radio se ha cambiado a ${this.volumenActual}`);
        }
    }
}