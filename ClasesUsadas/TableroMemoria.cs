using System;
using System.Collections.Generic;
using System.Linq;

namespace JuegoMemoriaWPF.Modelos
{
    /// <summary>
    /// Representa el tablero del juego.
    /// Usa composición: el tablero crea y contiene sus propias cartas.
    /// </summary>
    public class TableroMemoria
    {
        private readonly List<CartaMemoria> _cartas;

        public IReadOnlyList<CartaMemoria> Cartas => _cartas;

        public int Filas { get; }
        public int Columnas { get; }

        public TableroMemoria(IEnumerable<string> rutasImagenes, IDificultad dificultad)
        {
            if (dificultad == null) throw new ArgumentNullException(nameof(dificultad));

            Filas = dificultad.Filas;
            Columnas = dificultad.Columnas;

            int cantidadCartas = Filas * Columnas;
            int parejasNecesarias = cantidadCartas / 2;

            var listaRutas = rutasImagenes.ToList();
            if (!listaRutas.Any())
                throw new ArgumentException("Debe proporcionar al menos una imagen.");
            if (listaRutas.Count != parejasNecesarias)
                throw new ArgumentException($"Para esta dificultad se necesitan exactamente {parejasNecesarias} imágenes distintas.");

            _cartas = new List<CartaMemoria>();

            // Creamos dos cartas por cada ruta (pareja).
            int idPareja = 0;
            foreach (var ruta in listaRutas)
            {
                _cartas.Add(new CartaMemoria(idPareja, ruta));
                _cartas.Add(new CartaMemoria(idPareja, ruta));
                idPareja++;
            }

            // Mezclamos las cartas (algoritmo de Fisher-Yates).
            MezclarCartas();
        }

        private void MezclarCartas()
        {
            var random = new Random();
            for (int i = _cartas.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                var temp = _cartas[i];
                _cartas[i] = _cartas[j];
                _cartas[j] = temp;
            }
        }

        public CartaMemoria ObtenerCarta(int indice)
        {
            return _cartas[indice];
        }
    }
}
