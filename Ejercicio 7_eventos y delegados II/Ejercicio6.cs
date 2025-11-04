using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_7_eventos_y_delegados_II
{
    public class Ejercicio6
    {
        public class Tecnico
        {
            public int Id { get; set; }
            public string Nombre { get; set; }
            public string Especialidad { get; set; }
        }
        public class IncidenciaEventArgs : EventArgs
        {
            public int IDIncidencia { get; }
            public string NombreCliente { get; }
            public string DescripcionProblema { get; }

            public IncidenciaEventArgs(int id, string cliente, string descripcion)
            {
                IDIncidencia = id;
                NombreCliente = cliente;
                DescripcionProblema = descripcion;
            }
        }
        public class GestorIncidencias
        {
            private int _contadorIncidencias = 0;

            public event EventHandler<IncidenciaEventArgs> IncidenciaReportada;

            public void ReportarIncidencia(string cliente, string problema)
            {
                _contadorIncidencias++;
                int nuevoId = _contadorIncidencias;

                Console.WriteLine($"\n[GestorIncidencias]: Recibida nueva incidencia #{nuevoId} de '{cliente}'...");

                IncidenciaEventArgs args = new IncidenciaEventArgs(nuevoId, cliente, problema);

                OnIncidenciaReportada(args);
            }

            protected virtual void OnIncidenciaReportada(IncidenciaEventArgs e)
            {
                IncidenciaReportada?.Invoke(this, e);
            }
        }
        public class ServicioTecnico
        {
            private Tecnico[] _equipoTecnico;
            private Random _selectorAleatorio = new Random();

            public ServicioTecnico()
            {
                _equipoTecnico = new Tecnico[]
                {
            new Tecnico { Id = 101, Nombre = "Ana García", Especialidad = "Hardware" },
            new Tecnico { Id = 102, Nombre = "Luis Torres", Especialidad = "Software" },
            new Tecnico { Id = 103, Nombre = "Raquel Vega", Especialidad = "Redes" }
                };

                Console.WriteLine($"Servicio Técnico inicializado con {_equipoTecnico.Length} técnicos.");
            }

            public void OnIncidenciaReportada(object sender, IncidenciaEventArgs e)
            {
                int indiceAleatorio = _selectorAleatorio.Next(0, _equipoTecnico.Length);

                Tecnico tecnicoAsignado = _equipoTecnico[indiceAleatorio];

                Console.WriteLine($"*** SERVICIO TÉCNICO ***");
                Console.WriteLine($"  Clasificando incidencia #{e.IDIncidencia}...");
                Console.WriteLine($"  ¡ASIGNADA! Técnico: {tecnicoAsignado.Nombre} (ID: {tecnicoAsignado.Id}, Esp: {tecnicoAsignado.Especialidad}).");
            }
        }
        public class ServicioNotificacionCliente
        {
            public void OnIncidenciaReportada(object sender, IncidenciaEventArgs e)
            {
                Console.WriteLine($"--- NOTIFICACIÓN AL CLIENTE (EMAIL) ---");
                Console.WriteLine($"  Estimado/a {e.NombreCliente},");
                Console.WriteLine($"  Hemos recibido su reporte: '{e.DescripcionProblema}'.");
                Console.WriteLine($"  Su número de incidencia es: #{e.IDIncidencia}.");
                Console.WriteLine($"  Un técnico revisará su caso pronto.");
            }
        }
        public class ServicioRegistroIncidencias
        {
            public void OnIncidenciaReportada(object sender, IncidenciaEventArgs e)
            {
                Console.WriteLine($"... (REGISTRO BBDD) ...");
                Console.WriteLine($"  Guardando en BBDD: Incidencia #{e.IDIncidencia}");
                Console.WriteLine($"  Cliente: {e.NombreCliente}");
                Console.WriteLine($"  Fecha: {DateTime.Now}");
                Console.WriteLine($"  Estado: 'Abierta'");
            }
        }
        public static void Ejecutar()
        {
            Console.WriteLine("Iniciando Sistema de Gestión de Incidencias...");
            Console.WriteLine("---------------------------------------------");

            var gestor = new GestorIncidencias();
            var servicioTecnico = new ServicioTecnico();
            var notificacionCliente = new ServicioNotificacionCliente();
            var registroBBDD = new ServicioRegistroIncidencias();

            gestor.IncidenciaReportada += servicioTecnico.OnIncidenciaReportada;
            gestor.IncidenciaReportada += notificacionCliente.OnIncidenciaReportada;
            gestor.IncidenciaReportada += registroBBDD.OnIncidenciaReportada;

            Console.WriteLine("---------------------------------------------");

            gestor.ReportarIncidencia("David Pérez", "La impresora no funciona");
            gestor.ReportarIncidencia("Inés Morales", "No puedo acceder al servidor de archivos");
        }
    }
}
