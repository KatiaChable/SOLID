class Jugador
  attr_accessor :nombre, :puntos, :vidas

  def initialize(nombre)
    @nombre = nombre
    @puntos = 0
    @vidas = 3
  end
end

class Moneda
  def valor_puntos; 100; end
end

class Goomba
  def dano_ataque; 1; end
end

class SistemaDeAudio
  def reproducir(evento)
    sonidos = {
      moneda: "'ding.mp3",
      dano: "'ouch.mp3'",
      game_over: "'game_over.mp3'"
    }
    puts sonidos[evento]
  end
end

class SistemaDePuntuación
  def sumar_puntos(jugador, cantidad)
    jugador.puntos += cantidad
    puts "[+#{cantidad}] pts Marcador: #{jugador.puntos}"
  end
end

class SistemaDeSalud
  def recibir_dano(jugador, cantidad)
    return if cantidad <= 0
    jugador.vidas -= cantidad
    jugador.vidas = 0 if jugador.vidas < 0
    puts "Daño recibido: #{cantidad}. Vidas restantes: #{jugador.vidas}"
  end
end

mario = Jugador.new("Mario")
audio = SistemaDeAudio.new
marcador = SistemaDePuntuación.new
salud = SistemaDeSalud.new
moneda = Moneda.new
goomba = Goomba.new

puts "-- Inciando nivel 1-1 --"
marcador.sumar_puntos(mario, moneda.valor_puntos)
audio.reproducir(:moneda)

printf "¿Cuántos goomba se muestrán a mario?"
cantidad_goombas = gets.chomp.to_i

if cantidad_goombas < 0
  puts "Goombas negativos? Mejor digamos que lo atacaron 0 Goombas"
  cantidad_goombas.times = 0
end


salud.recibir_dano(mario, goomba.dano_ataque)
