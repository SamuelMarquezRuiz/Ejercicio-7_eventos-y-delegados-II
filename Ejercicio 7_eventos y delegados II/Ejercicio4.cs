using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_7_eventos_y_delegados_II
{
    public class Ejercicio4
    {
        private class Stock
        {
            public string NombreProducto { get; set; }
            public int NivelActual { get; set; }
        }
        private class StockEventArgs : EventArgs
        {
            public Stock Stock { get; set; }
        }
        private class ControlStock
        {
            public event EventHandler<StockEventArgs> StockBajo;
            public void ComprobarStock(string producto, int nivelActual, int nivelMinimo)
            {
                Console.WriteLine($"\nControlStock: Comprobando stock de {producto}...");
                System.Threading.Thread.Sleep(200);
                if (nivelActual < nivelMinimo)
                {
                    var stock = new Stock() { NombreProducto = producto, NivelActual = nivelActual };
                    StockBajo?.Invoke(this, new StockEventArgs() { Stock = stock });
                }
                else
                {
                    Console.WriteLine($"ControlStock: Nivel suficiente para {producto} ({nivelActual}).");
                }
            }
        }
        private class ServicioPedidoReposicion
        {
            public void OnStockBajo(object sender, StockEventArgs e)
            {
                Console.WriteLine($"ServicioPedidoReposicion: Generando pedido de reposición para {e.Stock.NombreProducto}. Nivel actual: {e.Stock.NivelActual}.");
            }
        }
        private class ServicioAlertaStock
        {
            public void OnStockBajo(object sender, StockEventArgs e)
            {
                System.Threading.Thread.Sleep(150);
                Console.WriteLine($"Alerta -> Stock bajo en {e.Stock.NombreProducto}. Nivel: {e.Stock.NivelActual}.");
            }
        }
        public static void Ejecutar()
        {
            ControlStock controlStock = new ControlStock();
            ServicioPedidoReposicion servicioPedidoReposicion = new ServicioPedidoReposicion();
            ServicioAlertaStock servicioAlertaStock = new ServicioAlertaStock();

            controlStock.StockBajo += servicioPedidoReposicion.OnStockBajo;
            controlStock.StockBajo += servicioAlertaStock.OnStockBajo;

            controlStock.ComprobarStock("Pipas", 5, 10);
        }
    }
}
