using System;

namespace JuegoMemoriaWPF.Modelos
{
    /// <summary>
    /// Representa una carta del juego de memoria.
    /// </summary>
    public class CartaMemoria
    {
        /// <summary>
        /// Identificador de pareja. Dos cartas con el mismo IdPareja forman una pareja.
        /// </summary>
        public int IdPareja { get; }

        /// <summary>
        /// Ruta de la imagen que se muestra al voltear la carta.
        /// </summary>
        public string RutaImagen { get; }

        public bool EstaRevelada { get; set; }
        public bool EstaEncontrada { get; set; }

        public CartaMemoria(int idPareja, string rutaImagen)
        {
            IdPareja = idPareja;
            RutaImagen = rutaImagen ?? throw new ArgumentNullException(nameof(rutaImagen));
        }

        // Sobrecarga de operadores para comparar cartas por IdPareja.
        public static bool operator ==(CartaMemoria? a, CartaMemoria? b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return a.IdPareja == b.IdPareja;
        }

        public static bool operator !=(CartaMemoria? a, CartaMemoria? b)
        {
            return !(a == b);
        }

        public override bool Equals(object? obj)
        {
            if (obj is CartaMemoria otra)
                return this == otra;
            return false;
        }

        public override int GetHashCode()
        {
            return IdPareja.GetHashCode();
        }
    }
}
