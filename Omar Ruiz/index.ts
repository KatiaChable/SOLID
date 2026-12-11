import { Tv } from './Tv';
import { Radio } from './Radio';
import { ControlRemoto } from './ControlRemoto';
import { ControlRemotoAvanzado } from './ControlRemotoAvanzado';

const television = new Tv();
const radio = new Radio();

const controlTv = new ControlRemoto(television);
const controlRadio = new ControlRemoto(radio);

const controlRadioPro = new ControlRemotoAvanzado(radio);
const controlTvPro = new ControlRemotoAvanzado(television);

controlTv.apagar();
controlTv.encender();
controlTvPro.mute();
controlRadioPro.mute();

