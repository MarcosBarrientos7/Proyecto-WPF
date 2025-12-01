using System.Linq;
using System.Windows;
using JuegoMemoriaWPF.Modelos;
using JuegoMemoriaWPF.Servicios;

namespace JuegoMemoriaWPF
{
    /// <summary>
    /// Ventana separada para registrar nuevos jugadores.
    /// Contiene validaciones básicas.
    /// </summary>
    public partial class VentanaRegistro : Window
    {
        private readonly ServicioArchivosUsuarios _servicioUsuarios;

        public VentanaRegistro(ServicioArchivosUsuarios servicioUsuarios)
        {
            InitializeComponent();
            _servicioUsuarios = servicioUsuarios;
        }

        private void BtnRegistrar_Click(object sender, RoutedEventArgs e)
        {
            string nombre = txtUsuarioRegistro.Text.Trim();
            string contrasena = txtContrasenaRegistro.Password.Trim();
            string confirmacion = txtContrasenaConfirmacion.Password.Trim();

            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("El nombre de usuario no puede estar vacío.");
                return;
            }

            if (string.IsNullOrWhiteSpace(contrasena))
            {
                MessageBox.Show("La contraseña no puede estar vacía.");
                return;
            }

            if (contrasena.Length < 3)
            {
                MessageBox.Show("La contraseña debe tener al menos 3 caracteres.");
                return;
            }

            if (contrasena != confirmacion)
            {
                MessageBox.Show("Las contraseñas no coinciden.");
                return;
            }

            var jugadores = _servicioUsuarios.CargarJugadores();
            if (jugadores.Any(j => j.NombreUsuario.ToLower() == nombre.ToLower()))
            {
                MessageBox.Show("Ya existe un jugador con ese nombre.");
                return;
            }

            var nuevo = new Jugador(nombre, contrasena);
            jugadores.Add(nuevo);
            _servicioUsuarios.GuardarJugadores(jugadores);

            MessageBox.Show("Jugador registrado correctamente.");
            this.Close();
        }

        private void BtnCerrar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
