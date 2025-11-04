using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_7_eventos_y_delegados_II
{
    public class Ejercicio1
    {
        private class Produccion
        {
            public string NombreProducto { get; set; }
            public TimeSpan TiempoProduccion { get; set; }
        }
        private class ProduccionEventArgs : EventArgs
        {
            public Produccion Produccion { get; set; }
        }
        private class ProcesoProduccion
        {
            public event EventHandler<ProduccionEventArgs> ProduccionCompletada;
            public void IniciarProceso(string nombreProducto, TimeSpan tiempoProduccion)
            {
                Console.WriteLine($"\nIniciando producción de '{nombreProducto}'...");
                System.Threading.Thread.Sleep(500);
                var produccion = new Produccion() { NombreProducto = nombreProducto, TiempoProduccion = tiempoProduccion };
                ProduccionCompletada?.Invoke(this, new ProduccionEventArgs() { Produccion = produccion });
            }
        }
        private class ServicioNotificacion
        {
            public void OnProduccionCompletada(object sender, ProduccionEventArgs e)
            {
                Console.WriteLine($"Notificación: La producción de '{e.Produccion.NombreProducto}' se completó.");
            }
        }
        private class ServicioRegistroProduccion
        {
            public void OnProduccionCompletada(object sender, ProduccionEventArgs e)
            {
                System.Threading.Thread.Sleep(500);
                Console.WriteLine($"Registro actualizado: [Producto: '{e.Produccion.NombreProducto}' | Tiempo: '{e.Produccion.TiempoProduccion}']");
            }
        }
        public static void Ejecutar()
        {
            ProcesoProduccion procesoProduccion = new ProcesoProduccion();
            ServicioNotificacion servicioNotificacion = new ServicioNotificacion();
            ServicioRegistroProduccion servicioRegistroProduccion = new ServicioRegistroProduccion();

            procesoProduccion.ProduccionCompletada += servicioNotificacion.OnProduccionCompletada;
            procesoProduccion.ProduccionCompletada += servicioRegistroProduccion.OnProduccionCompletada;

            TimeSpan tiempo = new TimeSpan(0, 0, 15);
            procesoProduccion.IniciarProceso("Albaricoques", tiempo);
        }
    }
}
