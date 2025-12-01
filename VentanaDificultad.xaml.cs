using JuegoMemoriaWPF.Modelos;
using System.Linq;
using System.Windows;

namespace JuegoMemoriaWPF
{
    /// <summary>
    /// Ventana para seleccionar la dificultad del juego.
    /// </summary>
    public partial class VentanaDificultad : Window
    {
        public IDificultad? DificultadSeleccionada { get; private set; }

        public VentanaDificultad()
        {
            InitializeComponent();
        }

        private void BtnAceptar_Click(object sender, RoutedEventArgs e)
        {
            if (rbFacil.IsChecked == true)
            {
                DificultadSeleccionada = new DificultadFacil();
            }
            else if (rbMedia.IsChecked == true)
            {
                DificultadSeleccionada = new DificultadMedia();
            }
            else if (rbDificil.IsChecked == true)
            {
                DificultadSeleccionada = new DificultadDificil();
            }

            if (DificultadSeleccionada != null)
            {
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Selecciona una dificultad.");
            }
        }

        private void BtnCancelar_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void rbDificil_Checked(object sender, RoutedEventArgs e)
        {
            // Buscar la ventana VentanaJuego abierta
            VentanaJuego vj = Application.Current.Windows
                                 .OfType<VentanaJuego>()
                                 .FirstOrDefault();

            // Cambiar el Height si la ventana existe
            if (vj != null)
            {
                vj.Height = 900; // nuevo alto
            }
        }
        private void rbMedia_Checked(object sender, RoutedEventArgs e)
        {
            // Buscar la ventana VentanaJuego abierta
            VentanaJuego vj = Application.Current.Windows
                                 .OfType<VentanaJuego>()
                                 .FirstOrDefault();

            // Cambiar el Height si la ventana existe
            if (vj != null)
            {
                vj.Height = 700; // nuevo alto
            }
        }

        private void rbFacil_Checked(object sender, RoutedEventArgs e)
        {
            // Buscar la ventana VentanaJuego abierta
            VentanaJuego vj = Application.Current.Windows
                                 .OfType<VentanaJuego>()
                                 .FirstOrDefault();

            // Cambiar el Height si la ventana existe
            if (vj != null)
            {
                vj.Height = 600; // nuevo alto
            }
        }

    }
}
