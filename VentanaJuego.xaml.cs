using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using System.Text.Json;
using JuegoMemoriaWPF.Modelos;

namespace JuegoMemoriaWPF
{
    /// <summary>
    /// Ventana donde se juega el juego de memoria.
    /// Incluye:
    /// - Validaciones de imágenes
    /// - Colores personalizados
    /// - Miniaturas de las imágenes cargadas
    /// - Botones para regresar al inicio y salir
    /// - Lógica de reconocimiento de parejas en la interfaz
    /// - Exportación de resultados a TXT y JSON
    /// </summary>
    public partial class VentanaJuego : Window
    {
        private readonly Jugador _jugador;
        private readonly List<string> _rutasImagenes = new List<string>();
        private JuegoMemoria? _juego;
        private IDificultad? _dificultadActual;
        private int _imagenesRequeridas = 0;

        // Índices de las cartas seleccionadas en el turno actual.
        private int? _indicePrimeraSeleccion;
        private int? _indiceSegundaSeleccion;

        private bool _bloquearClicks = false;


        // Temporizador del juego (tiempo límite según dificultad).
        private System.Windows.Threading.DispatcherTimer? _temporizadorJuego;
        private int _segundosRestantes = 0;


        public VentanaJuego(Jugador jugador)
        {
            InitializeComponent();
            _jugador = jugador;
            lblJugador.Text = _jugador.NombreUsuario;
            lblDificultadSeleccionada.Text = "(ninguna)";
            lblTiempo.Text = "00:00";
            lblCuentaRegresiva.Text = "-";
            ActualizarEstadisticas();
        }

        private void BtnSeleccionarDificultad_Click(object sender, RoutedEventArgs e)
        {
            // No permitir cambiar de dificultad si ya hay un juego en curso y no ha terminado.
            if (_juego != null && !_juego.JuegoCompletado())
            {
                MessageBox.Show("No puedes cambiar la dificultad mientras hay una partida en curso. Termina o cierra el juego primero.");
                return;
            }

            var ventana = new VentanaDificultad
            {
                Owner = this
            };

            if (ventana.ShowDialog() == true && ventana.DificultadSeleccionada != null)
            {
                _dificultadActual = ventana.DificultadSeleccionada;
                _imagenesRequeridas = (_dificultadActual.Filas * _dificultadActual.Columnas) / 2;
                lblDificultadSeleccionada.Text = $"{_dificultadActual.Nombre} ({_imagenesRequeridas} imágenes)";

                // Al cambiar dificultad, limpiamos imágenes cargadas para evitar inconsistencias.
                _rutasImagenes.Clear();
                ActualizarListaImagenes();
            }
        }

        private void BtnCargarImagenes_Click(object sender, RoutedEventArgs e)
        {
            // No permitir cambiar imágenes si hay una partida en curso sin terminar.
            if (_juego != null && !_juego.JuegoCompletado())
            {
                MessageBox.Show("No puedes modificar las imágenes mientras hay una partida en curso. Termina o cierra el juego primero.");
                return;
            }

            if (_dificultadActual == null || _imagenesRequeridas <= 0)
            {
                MessageBox.Show("Primero debes seleccionar una dificultad.");
                return;
            }

            int maxPermitidas = _imagenesRequeridas;
            int actuales = _rutasImagenes.Count;

            if (actuales >= maxPermitidas)
            {
                MessageBox.Show($"Ya alcanzaste el máximo de {maxPermitidas} imágenes para la dificultad seleccionada.");
                return;
            }

            var dlg = new OpenFileDialog
            {
                Filter = "Imágenes|*.png;*.jpg;*.jpeg;*.bmp",
                Multiselect = true,
                Title = "Selecciona imágenes para el juego de memoria"
            };

            if (dlg.ShowDialog() == true)
            {
                var distintas = dlg.FileNames.Distinct().ToList();

                int agregadas = 0;
                var repetidas = new List<string>();
                var excedidas = new List<string>();

                foreach (var ruta in distintas)
                {
                    if (_rutasImagenes.Any(r => string.Equals(r, ruta, StringComparison.OrdinalIgnoreCase)))
                    {
                        repetidas.Add(System.IO.Path.GetFileName(ruta));
                    }
                    else
                    {
                        if (_rutasImagenes.Count < maxPermitidas)
                        {
                            _rutasImagenes.Add(ruta);
                            agregadas++;
                        }
                        else
                        {
                            excedidas.Add(System.IO.Path.GetFileName(ruta));
                        }
                    }
                }

                ActualizarListaImagenes();

                if (agregadas > 0)
                {
                    MessageBox.Show($"Se agregaron {agregadas} imagen(es) nueva(s). Ahora tienes {_rutasImagenes.Count} de {maxPermitidas}.");
                }

                if (repetidas.Count > 0)
                {
                    string mensaje = "Las siguientes imágenes ya estaban cargadas:\n" +
                                     string.Join("\n", repetidas) +
                                     "\n\nImagen repetida, seleccione otra.";
                    MessageBox.Show(mensaje);
                }


                if (excedidas.Count > 0)
                {
                    string mensajeLimite = "No se agregaron estas imágenes porque se alcanzó el límite para esta dificultad:\n" +
                                           string.Join("\n", excedidas);
                    MessageBox.Show(mensajeLimite);
                }
            }
        }


private void ActualizarListaImagenes()
        {
            lstImagenes.Items.Clear();

            foreach (var ruta in _rutasImagenes)
            {
                var panel = new StackPanel { Orientation = Orientation.Vertical, Margin = new Thickness(5) };

                var borde = new Border
                {
                    BorderBrush = new SolidColorBrush(Color.FromRgb(100, 100, 180)),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(4),
                    Padding = new Thickness(3),
                    Background = new SolidColorBrush(Color.FromRgb(40, 40, 80))
                };

                var imagen = new Image
                {
                    Width = 60,
                    Height = 60,
                    Stretch = Stretch.UniformToFill
                };

                try
                {
                    imagen.Source = new BitmapImage(new Uri(ruta));
                }
                catch
                {
                    // Si no se puede cargar, la dejamos sin imagen.
                }

                borde.Child = imagen;
                panel.Children.Add(borde);

                var nombre = new TextBlock
                {
                    Text = Path.GetFileName(ruta),
                    Foreground = Brushes.White,
                    FontSize = 10,
                    TextAlignment = TextAlignment.Center,
                    TextWrapping = TextWrapping.Wrap
                };
                panel.Children.Add(nombre);

                var item = new ListBoxItem
                {
                    Content = panel,
                    Tag = ruta
                };

                lstImagenes.Items.Add(item);
            }
        }

        private void BtnEliminarImagen_Click(object sender, RoutedEventArgs e)
        {
            if (_juego != null)
            {
                MessageBox.Show("No puedes eliminar imágenes mientras un juego está en curso.");
                return;
            }

            if (lstImagenes.SelectedItem is ListBoxItem item && item.Tag is string ruta)
            {
                _rutasImagenes.Remove(ruta);
                ActualizarListaImagenes();
            }
            else
            {
                MessageBox.Show("Selecciona una imagen de la lista para eliminarla.");
            }
        }

        private async void BtnIniciarJuego_Click(object sender, RoutedEventArgs e)
        {
            if (_juego != null && !_juego.JuegoCompletado())
            {
                MessageBox.Show("Ya hay una partida en curso. Si quieres comenzar otra, regresa al inicio o cierra esta ventana.");
                return;
            }

            if (_dificultadActual == null || _imagenesRequeridas <= 0)
            {
                MessageBox.Show("Primero debes seleccionar una dificultad.");
                return;
            }

            if (_rutasImagenes.Count == 0)
            {
                MessageBox.Show($"Debes cargar exactamente {_imagenesRequeridas} imágenes para la dificultad seleccionada.");
                return;
            }

            if (_rutasImagenes.Count != _imagenesRequeridas)
            {
                MessageBox.Show($"Actualmente tienes {_rutasImagenes.Count} imágenes. Deben ser exactamente {_imagenesRequeridas}.");
                return;
            }

            int cantidadCartas = _dificultadActual.Filas * _dificultadActual.Columnas;
            int parejasNecesarias = cantidadCartas / 2;

            var imagenesDistintas = _rutasImagenes.Distinct().ToList();

            if (imagenesDistintas.Count != parejasNecesarias)
            {
                MessageBox.Show($"Se necesitan exactamente {parejasNecesarias} imágenes distintas. Actualmente hay {imagenesDistintas.Count}.");
                return;
            }

            // Reiniciamos el estado de selección y bloqueo para un nuevo juego.
            _indicePrimeraSeleccion = null;
            _indiceSegundaSeleccion = null;
            _bloquearClicks = true; // bloqueamos clicks durante la vista previa

            var tablero = new TableroMemoria(imagenesDistintas, _dificultadActual);
            _juego = new JuegoMemoria(tablero, _jugador);
            _juego.CambioDeEstado += () => Dispatcher.Invoke(ActualizarEstadisticas);

            panelCartas.Rows = tablero.Filas;
            panelCartas.Columns = tablero.Columnas;
            panelCartas.Children.Clear();

            for (int i = 0; i < tablero.Cartas.Count; i++)
            {
                var boton = new Button
                {
                    Tag = i,
                    Margin = new Thickness(5),
                    Height = 80,
                    Background = new SolidColorBrush(Color.FromRgb(70, 70, 120)),
                    Foreground = Brushes.White,
                    FontWeight = FontWeights.Bold,
                    Content = "?"
                };
                boton.Click += Carta_Click;
                panelCartas.Children.Add(boton);
            }

            ActualizarEstadisticas();

            // --- Vista previa con cuenta regresiva y "animación" de voltear ---
            int segundosPreview = 3;
            for (int s = segundosPreview; s >= 1; s--)
            {
                lblCuentaRegresiva.Text = s.ToString();

                // Revelamos todas las cartas (como si se voltearan).
                foreach (var carta in _juego.Tablero.Cartas)
                    carta.EstaRevelada = true;
                ActualizarTableroVisual();

                await System.Threading.Tasks.Task.Delay(1000);
            }

            // Ocultamos todas las cartas después de la vista previa.
            foreach (var carta in _juego.Tablero.Cartas)
                carta.EstaRevelada = false;
            lblCuentaRegresiva.Text = "-";
            ActualizarTableroVisual();

            // --- Inicia el tiempo límite según la dificultad ---
            IniciarTemporizadorPorDificultad();

            _bloquearClicks = false;
        }

        private void IniciarTemporizadorPorDificultad()
        {
            if (_dificultadActual == null)
                return;

            // Asignamos tiempo límite según la dificultad
            // (puedes ajustar los valores a lo que quieras).
            if (_dificultadActual is DificultadFacil)
                _segundosRestantes = 120; // 2 minutos
            else if (_dificultadActual is DificultadMedia)
                _segundosRestantes = 90;  // 1.5 minutos
            else if (_dificultadActual is DificultadDificil)
                _segundosRestantes = 60;  // 1 minuto
            else
                _segundosRestantes = 90;

            if (_temporizadorJuego != null)
            {
                _temporizadorJuego.Stop();
            }

            _temporizadorJuego = new System.Windows.Threading.DispatcherTimer();
            _temporizadorJuego.Interval = TimeSpan.FromSeconds(1);
            _temporizadorJuego.Tick += TemporizadorJuego_Tick;
            _temporizadorJuego.Start();

            ActualizarEtiquetaTiempo();
        }

        private void TemporizadorJuego_Tick(object? sender, EventArgs e)
        {
            if (_segundosRestantes > 0)
            {
                _segundosRestantes--;
                ActualizarEtiquetaTiempo();

                // Si el jugador completó el juego antes de que acabe el tiempo, detenemos el timer.
                if (_juego != null && _juego.JuegoCompletado())
                {
                    _temporizadorJuego?.Stop();
                }
            }
            else
            {
                // Tiempo agotado
                _temporizadorJuego?.Stop();
                _bloquearClicks = true;

                MessageBox.Show("Se acabó el tiempo.", "Tiempo agotado");

                // Guardamos resultado parcial también.
                GuardarResultado();
            }
        }

        private void ActualizarEtiquetaTiempo()
        {
            int minutos = _segundosRestantes / 60;
            int segundos = _segundosRestantes % 60;
            lblTiempo.Text = $"{minutos:00}:{segundos:00}";
        }

private async void Carta_Click(object sender, RoutedEventArgs e)
        {
            if (_juego == null || _bloquearClicks)
                return;

            if (sender is not Button boton || boton.Tag is not int indice)
                return;

            var carta = _juego.Tablero.ObtenerCarta(indice);

            // Si la carta ya fue encontrada, no hacemos nada.
            if (carta.EstaEncontrada)
                return;

            // Si esta carta ya está revelada y es la primera seleccionada, ignoramos.
            if (_indicePrimeraSeleccion.HasValue && _indicePrimeraSeleccion.Value == indice)
                return;

            // Revelamos la carta actual.
            carta.EstaRevelada = true;
            ActualizarTableroVisual();

            if (_indicePrimeraSeleccion == null)
            {
                // Primer clic del turno.
                _indicePrimeraSeleccion = indice;
                return;
            }

            if (_indiceSegundaSeleccion == null)
            {
                // Segundo clic del turno.
                _indiceSegundaSeleccion = indice;

                // Registramos el movimiento.
                _juego.RegistrarMovimiento();

                var primera = _juego.Tablero.ObtenerCarta(_indicePrimeraSeleccion.Value);
                var segunda = carta;

                bool esPareja = primera.IdPareja == segunda.IdPareja;

                if (esPareja)
                {
                    // Marcamos como encontradas.
                    primera.EstaEncontrada = true;
                    segunda.EstaEncontrada = true;
                    _juego.RegistrarParejaEncontrada();

                    // Dejamos ambas reveladas y desactivadas.
                    ActualizarTableroVisual();

                    // Reiniciamos la selección para el siguiente turno.
                    _indicePrimeraSeleccion = null;
                    _indiceSegundaSeleccion = null;

                    // Verificamos si el juego terminó.
                    if (_juego.JuegoCompletado())
                    {
                        MessageBox.Show($"¡Felicidades! Terminaste el juego en {_juego.Movimientos} movimientos.");
                        GuardarResultado();
                    }
                }
                else
                {
                    // No es pareja: esperamos un poco y las ocultamos de nuevo.
                    _bloquearClicks = true;
                    await System.Threading.Tasks.Task.Delay(800);

                    primera.EstaRevelada = false;
                    segunda.EstaRevelada = false;
                    _indicePrimeraSeleccion = null;
                    _indiceSegundaSeleccion = null;
                    _bloquearClicks = false;

                    ActualizarTableroVisual();
                }

                ActualizarEstadisticas();
            }
        }

        private void GuardarResultado()
        {
            try
            {
                if (_juego == null)
                    return;

                string carpeta = "resultados";
                if (!Directory.Exists(carpeta))
                    Directory.CreateDirectory(carpeta);

                string dificultad = _dificultadActual?.Nombre ?? "Desconocida";

                // Archivo de texto (historial)
                string rutaTxt = Path.Combine(carpeta, $"resultado_{_jugador.NombreUsuario}.txt");
                string linea = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | " +
                               $"Jugador: {_jugador.NombreUsuario} | " +
                               $"Dificultad: {dificultad} | " +
                               $"Movimientos: {_juego.Movimientos} | " +
                               $"Parejas: {_juego.ParejasEncontradas}";
                File.AppendAllLines(rutaTxt, new[] { linea });

                // Archivo JSON (último resultado)
                string rutaJson = Path.Combine(carpeta, $"resultado_{_jugador.NombreUsuario}.json");
                var objeto = new
                {
                    FechaHora = DateTime.Now,
                    Jugador = _jugador.NombreUsuario,
                    Dificultad = dificultad,
                    Movimientos = _juego.Movimientos,
                    Parejas = _juego.ParejasEncontradas
                };
                var opciones = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(objeto, opciones);
                File.WriteAllText(rutaJson, json);

                MessageBox.Show($"Resultado guardado en:\n{rutaTxt}\n{rutaJson}", "Resultado guardado");
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo guardar el resultado: " + ex.Message);
            }
        }

        private void ActualizarTableroVisual()
        {
            if (_juego == null)
                return;

            for (int i = 0; i < panelCartas.Children.Count; i++)
            {
                var boton = (Button)panelCartas.Children[i];
                var carta = _juego.Tablero.ObtenerCarta(i);

                if (carta.EstaEncontrada)
                {
                    try
                    {
                        var imagen = new Image();
                        imagen.Source = new BitmapImage(new Uri(carta.RutaImagen));
                        boton.Content = imagen;
                    }
                    catch
                    {
                        boton.Content = "[img]";
                    }

                    boton.IsEnabled = false;
                    boton.Background = new SolidColorBrush(Color.FromRgb(46, 139, 87)); // verde
                }
                else if (carta.EstaRevelada)
                {
                    try
                    {
                        var imagen = new Image();
                        imagen.Source = new BitmapImage(new Uri(carta.RutaImagen));
                        boton.Content = imagen;
                    }
                    catch
                    {
                        boton.Content = "[img]";
                    }

                    boton.IsEnabled = true;
                    boton.Background = new SolidColorBrush(Color.FromRgb(90, 90, 150)); // revelada
                }
                else
                {
                    boton.Content = "?";
                    boton.IsEnabled = true;
                    boton.Background = new SolidColorBrush(Color.FromRgb(70, 70, 120)); // oculta
                }
            }
        }

        private void ActualizarEstadisticas()
        {
            if (_juego == null)
            {
                lblMovimientos.Text = "0";
                lblParejas.Text = "0";
            }
            else
            {
                lblMovimientos.Text = _juego.Movimientos.ToString();
                lblParejas.Text = _juego.ParejasEncontradas.ToString();
            }
        }

        private void BtnRegresarInicio_Click(object sender, RoutedEventArgs e)
        {
            // Regresamos a la ventana principal (inicio de sesión)
            var ventanaInicio = new MainWindow();
            ventanaInicio.Show();
            this.Close();
        }

        private void BtnSalir_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
