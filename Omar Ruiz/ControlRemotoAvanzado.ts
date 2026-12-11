import { Dispositivo } from './Dispositivo';
import { ControlRemoto } from './ControlRemoto';

export class ControlRemotoAvanzado extends ControlRemoto {
    mute(): void {
            this.dispositivo.cambiarVolumen(0);
            console.log('El dispositivo está muteado');
        }
    }