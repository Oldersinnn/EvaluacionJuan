using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvaluacionJuan
{
    internal class Acciones
    {
        Viajes v = new Viajes();
        public List<Viajes> lista = new List<Viajes>();

        public void Agregar()
        {
            Console.WriteLine("Cuantos viajes deseas agendar?");
            int num = Convert.ToInt32(Console.ReadLine());
            for (int i = 0; i < num; i++)
            {
                Console.WriteLine("Ingresa el destino: ");
                v.Destino = Console.ReadLine();

                Console.WriteLine("Ingresa el Pais: ");
                v.Pais = Console.ReadLine();

                Console.WriteLine("Ingresa la cantidad de dias de estancia: ");
                v.DuracionDias = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Ingresa el costo del viaje: ");
                v.Costo = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("Ingresa la fecha de salida: ");
                v.FechaSalida = Convert.ToDateTime(Console.ReadLine());

                lista.Add(new Viajes(v.Destino, v.Pais, v.DuracionDias, v.Costo, v.FechaSalida));
            }

        }

        public void Mostrar()
        {
            foreach (var viaje in lista)
            {

                Console.WriteLine("---------------------------------------------");
                Console.WriteLine($"Destino: {v.Destino}");
                Console.WriteLine($"Pais: {v.Pais}");
                Console.WriteLine($"Dias de estancia:{v.DuracionDias}");
                Console.WriteLine($"Costo del viaje: {v.Costo}");
                Console.WriteLine($"Fecha de salida:{v.FechaSalida}");
                Console.WriteLine("---------------------------------------------");
            }
        }

        public void ActualizarViaje()
        {
            Console.WriteLine("Ingresa ");
            string actualizarViaje = Console.ReadLine();
            Viajes Actualizar = lista.FirstOrDefault(viaje => viaje.Destino.ToLower() == actualizarViaje.ToLower());
            if (actualizarViaje != null)
            {
                Console.WriteLine("Ingresa el nuevo destino: ");
                Actualizar.Destino = Console.ReadLine();

                Console.WriteLine("Ingresa el nuevo Pais: ");
                Actualizar.Pais = Console.ReadLine();

                Console.WriteLine("iIngresa la nueva cantidad de dias de estancia: ");
                Actualizar.DuracionDias = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Ingresa el nuevo costo de viaje: ");
                Actualizar.Costo = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("Ingresa la nueva fecha de salida");
                Actualizar.FechaSalida = Convert.ToDateTime(Console.ReadLine());
            }
            else
            {
                Console.WriteLine("No se encontro el destino, favor de inrgesarl nuevamente");
            }
        }

        public void EliminarViaje()
        {
            Console.WriteLine("Ingresa el destino a eliminar: ");
            string eliminarviaje = Console.ReadLine();
            Viajes Eliminar = lista.FirstOrDefault(viaje => viaje.Destino.ToLower() == eliminarviaje.ToLower());
            if (Eliminar != null)
            {
                lista.Remove(Eliminar);
                Console.WriteLine("El viaje se borro exitosamente");
            }
            else
            {
                Console.WriteLine("No se encontro el destino ingresado");
            }
        }

        public List<Viajes> obtenerLista()
        {
            return lista;
        }
    }
}
