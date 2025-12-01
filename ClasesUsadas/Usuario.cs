using System;

namespace JuegoMemoriaWPF.Modelos
{
    /// <summary>
    /// Clase base abstracta que representa a un usuario del sistema.
    /// Aplica los pilares de abstracción, encapsulación y polimorfismo.
    /// </summary>
    public abstract class Usuario
    {
        // Encapsulación: campos privados con propiedades de solo lectura o lectura/escritura controlada.
        public string NombreUsuario { get; private set; }
        public string Contrasena { get; private set; }
        public bool EsAdministrador { get; protected set; }

        protected Usuario(string nombreUsuario, string contrasena)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario))
                throw new ArgumentException("El nombre de usuario no puede estar vacío.");

            NombreUsuario = nombreUsuario;
            Contrasena = contrasena;
        }

        /// <summary>
        /// Valida la contraseña recibida contra la del usuario.
        /// </summary>
        public bool ValidarContrasena(string contrasena)
        {
            return Contrasena == contrasena;
        }

        /// <summary>
        /// Método virtual que se sobreescribe en las clases hijas (polimorfismo).
        /// </summary>
        public virtual string ObtenerDescripcionRol()
        {
            return "Usuario del sistema";
        }
    }
}
