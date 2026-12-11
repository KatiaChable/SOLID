type Plan = "basico" | "intermedio" | "pro";

class User{
    constructor(
        private nombre: string,
        private email: string,
        private edad: number,
        private plan: Plan
    )
    {}
    getNombre(): string{
        return this.nombre;
    }
    getEmail(): string{
        return this.email;
    }
    getEdad(): number{
        return this.edad;
    }
    getPlan(): Plan{
        return this.plan;
    }
}

class Validadora{

    validarUsuario(user: User): boolean{
        if(user.getNombre().length < 1){
            console.log(`Nombre ${user.getNombre()} es demasiado corto`);
            return false;
        }
        if (user.getEdad() < 16){
            console.log("Debes ser mayor de 16");
            return false;
        }
        if (!user.getEmail().includes('@')){
            console.log(`El email ${user.getEmail()} no es un correo valido`);
            return false;
        }
        return true;
    }

}

class Factura{
    calcularPrecio(plan: Plan): number{
        const precios: Record<string, number> = {"basico" : 200, "intermedio": 499, "pro": 999};
        const precio = precios[user.getPlan()]
        return precio;
    }
    generarFactura(): string{
        const folio: string = `Club Deportivo - ${Date.toString()}`;
        const factura: string = `${folio}\nCliente: ${user.getNombre()} | Plan: ${user.getPlan()} | Total: ${this.calcularPrecio(user)}`;
        return factura;
    }
}

class ServicioCorreo{
    mandarEmailBienvenida(user: User): void{
        console.log(`Email enviado al correo: ${user.getEmail()}`);
        console.log(`Bienvenido ${user.getNombre()}\n`);
    }
}

class RepositorioBD{
    guardarEnBD(): boolean{
        console.log(`Insertando usuario dentro de la base de datos...`);
        console.log(`INSERT INTO users (nombre, email, edad, plan) VALUES('${user.getNombre()}, ${user.getEmail()}, ${user.getEdad()}, ${user.getPlan()}')`);
        return true;
    }
}

class ServicioDeportivo{
    constructor(
        private validor: Validadora,
        //private facturadora: Facturadora,
        private serviciocorreo: ServicioCorreo,
        private repositorio: RepositorioBD
    ){}
    registrarSuscripcion(user: User): boolean{
        if (this.validor.validarUsuario(user)){
            this.repositorio.guardarEnBD(user);
            this.serviciocorreo.mandarEmailBienvenida(user);
            console.log(`Usuario registrado con exito en el plan ${user.getPlan()}`);
            return true;
        }
        return false;
    }
}

const vogan = new User('Vaughan', 'estudiante@example.org', 38, "intermedio");
const britania = new ServicioDeportivo(new Validadora(), new Factura(), new ServicioCorreo(), new RepositorioBD());