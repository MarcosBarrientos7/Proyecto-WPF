using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using JuegoMemoriaWPF.Modelos;
using JuegoMemoriaWPF.Servicios;

namespace JuegoMemoriaWPF
{
    /// <summary>
    /// Ventana para el modo administrador.
    /// Permite eliminar cuentas y guardar cambios.
    /// </summary>
    public partial class VentanaAdministrador : Window
    {
        private readonly ServicioArchivosUsuarios _servicioUsuarios;
        private readonly Administrador _administrador;
        private readonly ObservableCollection<Jugador> _jugadoresObservable;

        public VentanaAdministrador(List<Jugador> jugadores, ServicioArchivosUsuarios servicio, Administrador admin)
        {
            InitializeComponent();
            _servicioUsuarios = servicio;
            _administrador = admin;

            // ObservableCollection permite que el DataGrid se actualice automáticamente.
            _jugadoresObservable = new ObservableCollection<Jugador>(jugadores);
            gridJugadores.ItemsSource = _jugadoresObservable;
        }

        private void BtnEliminarJugador_Click(object sender, RoutedEventArgs e)
        {
            if (gridJugadores.SelectedItem is Jugador jugadorSeleccionado)
            {
                if (MessageBox.Show($"¿Seguro que deseas eliminar al jugador '{jugadorSeleccionado.NombreUsuario}'?",
                    "Confirmar eliminación", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    _jugadoresObservable.Remove(jugadorSeleccionado);
                }
            }
            else
            {
                MessageBox.Show("Selecciona un jugador primero.");
            }
        }

        private void BtnGuardarCambios_Click(object sender, RoutedEventArgs e)
        {
            _servicioUsuarios.GuardarJugadores(_jugadoresObservable.ToList());
            MessageBox.Show("Cambios guardados.");
        }

        private void BtnCerrar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
