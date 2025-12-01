using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using JuegoMemoriaWPF.Modelos;

namespace JuegoMemoriaWPF.Servicios
{
    /// <summary>
    /// Servicio sencillo para guardar y cargar jugadores en un archivo de texto.
    /// Incluye validaciones mínimas para evitar errores al leer.
    /// </summary>
    public class ServicioArchivosUsuarios
    {
        private readonly string _rutaArchivo;

        public ServicioArchivosUsuarios(string rutaArchivo)
        {
            _rutaArchivo = rutaArchivo;
        }

        public List<Jugador> CargarJugadores()
        {
            var lista = new List<Jugador>();

            if (!File.Exists(_rutaArchivo))
                return lista;

            foreach (var linea in File.ReadAllLines(_rutaArchivo))
            {
                // Formato: nombre|contrasena|mejoresPuntos
                var partes = linea.Split('|');
                if (partes.Length >= 2)
                {
                    string nombre = partes[0];
                    string contrasena = partes[1];
                    int mejoresPuntos = 0;
                    if (partes.Length >= 3)
                        int.TryParse(partes[2], out mejoresPuntos);

                    var jugador = new Jugador(nombre, contrasena)
                    {
                        MejoresPuntos = mejoresPuntos
                    };
                    lista.Add(jugador);
                }
            }

            return lista;
        }

        public void GuardarJugadores(IEnumerable<Jugador> jugadores)
        {
            var lineas = jugadores.Select(j => $"{j.NombreUsuario}|{j.Contrasena}|{j.MejoresPuntos}");
            File.WriteAllLines(_rutaArchivo, lineas);
        }
    }
}
