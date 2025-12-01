using System.Collections.Generic;
using System.Linq;
using System.Windows;
using JuegoMemoriaWPF.Modelos;
using JuegoMemoriaWPF.Servicios;

namespace JuegoMemoriaWPF
{
    /// <summary>
    /// Ventana de inicio de sesión.
    /// El registro ahora se realiza en una ventana aparte.
    /// Incluye un botón específico para el modo administrador.
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly ServicioArchivosUsuarios _servicioUsuarios;

        // Código del administrador (puedes cambiarlo si quieres).
        private const string CodigoAdministrador = "ADMIN123";

        public MainWindow()
        {
            InitializeComponent();
            _servicioUsuarios = new ServicioArchivosUsuarios("usuarios.txt");
        }

        private List<Jugador> CargarJugadores()
        {
            // Siempre cargamos desde archivo para tener los datos actualizados
            return _servicioUsuarios.CargarJugadores();
        }

        private void BtnEntrar_Click(object sender, RoutedEventArgs e)
        {
            string nombre = txtUsuarioLogin.Text.Trim();
            string contrasena = txtContrasenaLogin.Password.Trim();

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(contrasena))
            {
                MessageBox.Show("Escribe usuario y contraseña.");
                return;
            }

            // Solo jugadores normales
            var listaJugadores = CargarJugadores();
            var jugador = listaJugadores.FirstOrDefault(j => j.NombreUsuario == nombre);

            if (jugador == null || !jugador.ValidarContrasena(contrasena))
            {
                MessageBox.Show("Usuario o contraseña incorrectos.");
                return;
            }

            var ventanaJuego = new VentanaJuego(jugador);
            ventanaJuego.Show();
            this.Close();
        }

        private void BtnAdmin_Click(object sender, RoutedEventArgs e)
        {
            string nombre = txtUsuarioLogin.Text.Trim();
            string contrasena = txtContrasenaLogin.Password.Trim();

            if (nombre.ToLower() != "admin")
            {
                MessageBox.Show("Para entrar al modo administrador el usuario debe ser 'admin'.");
                return;
            }

            if (contrasena != CodigoAdministrador)
            {
                MessageBox.Show("Código de administrador incorrecto.");
                return;
            }

            var jugadores = CargarJugadores();
            var admin = new Administrador("admin", CodigoAdministrador);
            var ventanaAdmin = new VentanaAdministrador(jugadores, _servicioUsuarios, admin);
            ventanaAdmin.Show();
            this.Close();
        }

        private void BtnIrRegistro_Click(object sender, RoutedEventArgs e)
        {
            var ventanaRegistro = new VentanaRegistro(_servicioUsuarios);
            ventanaRegistro.Owner = this;
            ventanaRegistro.ShowDialog();
        }
    }
}
