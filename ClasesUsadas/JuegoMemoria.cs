using System;
using System.Linq;


namespace JuegoMemoriaWPF.Modelos
{
    /// <summary>
    /// Representa una partida del juego de memoria.
    /// Mantiene las estadísticas del juego (movimientos y parejas encontradas)
    /// y una relación con el tablero (agregación) y el jugador.
    /// </summary>
    public class JuegoMemoria
    {
        public TableroMemoria Tablero { get; }
        public Usuario Jugador { get; }

        /// <summary>
        /// Cantidad de movimientos realizados (cada par de clics cuenta 1 movimiento).
        /// </summary>
        public int Movimientos { get; private set; }

        /// <summary>
        /// Cantidad de parejas encontradas correctamente.
        /// </summary>
        public int ParejasEncontradas { get; private set; }

        public event Action? CambioDeEstado;

        public JuegoMemoria(TableroMemoria tablero, Usuario jugador)
        {
            Tablero = tablero ?? throw new ArgumentNullException(nameof(tablero));
            Jugador = jugador ?? throw new ArgumentNullException(nameof(jugador));
        }

        /// <summary>
        /// Aumenta los movimientos en 1.
        /// </summary>
        public void RegistrarMovimiento()
        {
            Movimientos++;
            CambioDeEstado?.Invoke();
        }

        /// <summary>
        /// Registra que una pareja fue encontrada.
        /// </summary>
        public void RegistrarParejaEncontrada()
        {
            ParejasEncontradas++;
            CambioDeEstado?.Invoke();
        }

        /// <summary>
        /// Indica si el juego ya terminó (todas las parejas han sido encontradas).
        /// </summary>
        public bool JuegoCompletado()
        {
            // El juego se considera completado cuando todas las cartas han sido marcadas como encontradas.
            return Tablero.Cartas.All(c => c.EstaEncontrada);
        }
    }
}
