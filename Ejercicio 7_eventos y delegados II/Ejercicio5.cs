using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_7_eventos_y_delegados_II
{
    public class Ejercicio5
    {
        public class ReservaEventArgs : EventArgs
        {
            public string NombreCliente { get; }
            public string TipoHabitacion { get; }
            public DateTime FechaEntrada { get; }
            public DateTime FechaSalida { get; }
            
            public ReservaEventArgs(string nombreCliente, string tipoHabitacion, DateTime fechaEntrada, DateTime fechaSalida)
            {
                NombreCliente = nombreCliente;
                TipoHabitacion = tipoHabitacion;
                FechaEntrada = fechaEntrada;
                FechaSalida = fechaSalida;
            }
        }
        public class GestorReservas
        {
            public event EventHandler<ReservaEventArgs> ReservaConfirmada;
            public void ConfirmarReserva(string cliente, string habitacion, DateTime entrada, DateTime salida)
            {
                Console.WriteLine($"\n[GestorReservas]: Procesando reserva para {cliente} (Habitación: {habitacion})...");
                Console.WriteLine($"[GestorReservas]: ¡Reserva confirmada en el sistema!");
                ReservaEventArgs args = new ReservaEventArgs(cliente, habitacion, entrada, salida);
                OnReservaConfirmada(args);
            }
            protected virtual void OnReservaConfirmada(ReservaEventArgs e)
            {
                ReservaConfirmada?.Invoke(this, e);
            }
        }
        public class ServicioLimpieza
        {
            public void OnReservaConfirmada(object sender, ReservaEventArgs e)
            {
                DateTime diaLimpieza = e.FechaEntrada.AddDays(-1);

                Console.WriteLine($"*** SERVICIO DE LIMPIEZA ***");
                Console.WriteLine($"  ¡Alerta! Programar limpieza profunda para la habitación '{e.TipoHabitacion}' el día {diaLimpieza:d}.");
            }
        }
        public class ServicioNotificacionCliente
        {
            public void OnReservaConfirmada(object sender, ReservaEventArgs e)
            {
                Console.WriteLine($"--- NOTIFICACIÓN AL CLIENTE (EMAIL) ---");
                Console.WriteLine($"  Estimado/a {e.NombreCliente},");
                Console.WriteLine($"  Le confirmamos su reserva para una habitación '{e.TipoHabitacion}'.");
                Console.WriteLine($"  Fecha de entrada: {e.FechaEntrada:D}");
                Console.WriteLine($"  Fecha de salida: {e.FechaSalida:D}");
                Console.WriteLine($"  ¡Gracias por elegir nuestro hotel!");
            }
        }
        public static void Ejecutar()
        {
            var gestor = new GestorReservas();
            var servicioLimpieza = new ServicioLimpieza();
            var notificacionCliente = new ServicioNotificacionCliente();

            gestor.ReservaConfirmada += servicioLimpieza.OnReservaConfirmada;
            gestor.ReservaConfirmada += notificacionCliente.OnReservaConfirmada;

            gestor.ConfirmarReserva(
                "Elena Navarro",
                "Suite Vista al Mar",
                new DateTime(2025, 12, 20),
                new DateTime(2025, 12, 27)
            );

            gestor.ConfirmarReserva(
                "Marcos Rivas",
                "Habitación Doble Estándar",
                DateTime.Now.AddDays(30),
                DateTime.Now.AddDays(37)
            );
        }
    }
}
