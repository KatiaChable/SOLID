import { Dispositivo } from './Dispositivo';

export class Tv implements Dispositivo {
    private estaEncendido = false
    private volumen = 10

    encender(): void {
        if(this.estaEncendido) {
            console.log('El televisor ya está encendido.');
            return
        }
        console.log('Encendiendo el televisor...');
        this.estaEncendido = true
    }

    apagar(): void {
        if(!this.estaEncendido) {
            console.log('El televisor ya está apagado.');
            return
        }
        console.log('Apagando el televisor...');
        this.estaEncendido = false
    }

    cambiarVolumen(volumen: number): void {
        if(this.estaEncendido) {
            this.volumen = volumen
            console.log(`El volumen del televisor se ha cambiado a ${this.volumen}`);
        }
    }
}