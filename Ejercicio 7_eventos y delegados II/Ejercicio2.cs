using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_7_eventos_y_delegados_II
{
    public class Ejercicio2
    {
        private class Transmision
        {
            public string Titulo { get; set; }
            public TimeSpan Duracion { get; set; }
        }
        private class TransmisionEventArgs : EventArgs
        {
            public Transmision Transmision { get; set; }
        }
        private class ControlTransmision
        {
            public event EventHandler<TransmisionEventArgs> TransmisionFinalizada;
            public void FinalizarTransmision(string titulo, TimeSpan duracion)
            {
                Console.WriteLine($"\nFinalizando transmisión '{titulo}'...");
                System.Threading.Thread.Sleep(400);
                var transm = new Transmision() { Titulo = titulo, Duracion = duracion };
                TransmisionFinalizada?.Invoke(this, new TransmisionEventArgs() { Transmision = transm });
            }
        }
        private class ServicioNotificacionUsuario
        {
            public void OnTransmisionFinalizada(object sender, TransmisionEventArgs e)
            {
                Console.WriteLine($"Notificación: La transmisión '{e.Transmision.Titulo}' ha terminado.");
            }
        }
        private class ServicioRegistroEventos
        {
            public void OnTransmisionFinalizada(object sender, TransmisionEventArgs e)
            {
                System.Threading.Thread.Sleep(300);
                Console.WriteLine($"Registro actualizado: [Título: '{e.Transmision.Titulo}' | Duración: '{e.Transmision.Duracion}']");
            }
        }
        public static void Ejecutar()
        {
            ControlTransmision controlTransmision = new ControlTransmision();
            ServicioNotificacionUsuario servicioNotificacionUsuario = new ServicioNotificacionUsuario();
            ServicioRegistroEventos servicioRegistroEventos = new ServicioRegistroEventos();

            controlTransmision.TransmisionFinalizada += servicioNotificacionUsuario.OnTransmisionFinalizada;
            controlTransmision.TransmisionFinalizada += servicioRegistroEventos.OnTransmisionFinalizada;

            TimeSpan duracion = TimeSpan.FromMinutes(120);
            controlTransmision.FinalizarTransmision("Me voy a las maldivas y no vuelvo - Grenheir", duracion);
        }
    }
}
