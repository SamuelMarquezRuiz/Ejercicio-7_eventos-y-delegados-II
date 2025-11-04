using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_7_eventos_y_delegados_II
{
    public class Ejercicio3
    {
        private class Pedido
        {
            public string NombreCliente { get; set; }
            public string Articulos { get; set; }
        }
        private class PedidoEventArgs : EventArgs
        {
            public Pedido Pedido { get; set; }
        }
        private class GestorPedidos
        {
            public event EventHandler<PedidoEventArgs> PedidoConfirmado;
            public void ConfirmarPedido(string nombreCliente, string articulos)
            {
                Console.WriteLine($"\nConfirmando pedido para {nombreCliente}...");
                System.Threading.Thread.Sleep(300);
                var ped = new Pedido() { NombreCliente = nombreCliente, Articulos = articulos };
                PedidoConfirmado?.Invoke(this, new PedidoEventArgs() { Pedido = ped });
            }
        }
        private class ServicioCocina
        {
            public void OnPedidoConfirmado(object sender, PedidoEventArgs e)
            {
                Console.WriteLine($"Notificación: Preparando pedido para {e.Pedido.NombreCliente}. Artículos: {e.Pedido.Articulos}.");
            }
        }
        private class ServicioNotificacionCliente
        {
            public void OnPedidoConfirmado(object sender, PedidoEventArgs e)
            {
                System.Threading.Thread.Sleep(200);
                Console.WriteLine($"Registro actualizado: [Cliente: '{e.Pedido.NombreCliente}' | Artículos: '{e.Pedido.Articulos}']");
            }
        }
        public static void Ejecutar()
        {
            GestorPedidos gestorPedidos = new GestorPedidos();
            ServicioCocina servicioCocina = new ServicioCocina();
            ServicioNotificacionCliente servicioNotificacionCliente = new ServicioNotificacionCliente();

            gestorPedidos.PedidoConfirmado += servicioCocina.OnPedidoConfirmado;
            gestorPedidos.PedidoConfirmado += servicioNotificacionCliente.OnPedidoConfirmado;

            gestorPedidos.ConfirmarPedido("Juan Antonio", "1x Vaselina, 2x Pepinos");
        }
    }
}
