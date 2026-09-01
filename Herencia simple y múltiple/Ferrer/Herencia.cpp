#include <iostream>
using namespace std;

class Animal {
public:
    string nombre;

    Animal(string nombre) : nombre(nombre) {
        cout << "Animal constructor" << endl;
    }

    virtual void andar() {
        cout << nombre << " está andando" << endl;
    }
};

class Perro : public Animal {
public:
    Perro(string nombre) : Animal(nombre) {}

    void ladrar() {
        cout << nombre << " está ladrando" << endl;
    }
};

int main() {
    Perro perro1("Tilin");
    perro1.andar();
    perro1.ladrar();
    Pato pato1("Justin");
    Pato pato2("Claudia");
    pato1.graznar();
    pato2.graznar();

    return 0;
};

class Nadador : virtual public Animal{
    public:
    void andar(){
        cout << nombre << " está nadando" << endl;
    }
};

class Volador : virtual public Animal{
    public:
    Volador(string nombre) : Animal(nombre) {}
    void andar(){
        cout << nombre << " está volando" << endl;
    }
};

class Pato : public Nadador, public Volador, Animal{
    public:
    Pato(string nombre) : Nadador(nombre), Volador(nombre), Animal(nombre) {}
        void graznar(){
            cout << nombre << " está graznando" << endl;
        }
};