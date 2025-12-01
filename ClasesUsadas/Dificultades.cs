namespace JuegoMemoriaWPF.Modelos
{
    /// <summary>
    /// Interface que representa una dificultad del juego.
    /// Muestra el uso de interfaces.
    /// </summary>
    public interface IDificultad
    {
        string Nombre { get; }
        int Filas { get; }
        int Columnas { get; }
    }

    /// <summary>
    /// Fácil: 6 imágenes (6 parejas) -> 12 cartas en un tablero de 3x4.
    /// </summary>
    public class DificultadFacil : IDificultad
    {
        public string Nombre => "Fácil";
        public int Filas => 3;
        public int Columnas => 4;
    }

    /// <summary>
    /// Media: 8 imágenes (8 parejas) -> 16 cartas en un tablero de 4x4.
    /// </summary>
    public class DificultadMedia : IDificultad
    {
        public string Nombre => "Media";
        public int Filas => 4;
        public int Columnas => 4;
    }

    /// <summary>
    /// Difícil: 10 imágenes (10 parejas) -> 20 cartas en un tablero de 4x5.
    /// </summary>
    public class DificultadDificil : IDificultad
    {
        public string Nombre => "Difícil";
        public int Filas => 4;
        public int Columnas => 5;
    }
}
