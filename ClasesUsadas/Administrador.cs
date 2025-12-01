namespace JuegoMemoriaWPF.Modelos
{
    /// <summary>
    /// Representa a un administrador del sistema.
    /// Demuestra herencia y polimorfismo al sobreescribir el método del padre.
    /// </summary>
    public class Administrador : Usuario
    {
        public Administrador(string nombreUsuario, string contrasena)
            : base(nombreUsuario, contrasena)
        {
            EsAdministrador = true;
        }

        public override string ObtenerDescripcionRol()
        {
            return "Administrador";
        }
    }
}
