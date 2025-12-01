namespace JuegoMemoriaWPF.Modelos
{
    /// <summary>
    /// Representa a un jugador normal del juego.
    /// Hereda de Usuario (herencia).
    /// </summary>
    public class Jugador : Usuario
    {
        public int MejoresPuntos { get; set; }

        public Jugador(string nombreUsuario, string contrasena)
            : base(nombreUsuario, contrasena)
        {
            EsAdministrador = false;
        }

        public override string ObtenerDescripcionRol()
        {
            return "Jugador";
        }
    }
}
