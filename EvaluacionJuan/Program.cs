using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvaluacionJuan
{
    internal class Program
    {
        enum MenuOpciones
        {
            Agregar = 1,
            Mostrar,
            Actualizar,
            Eliminar,
            ExportarExcel,
            Salir
        } 
        static void Main(string[] args)
        {
            Acciones acciones = new Acciones();
            ExportarExcel e = new ExportarExcel();
            bool continuar = true;

            while (continuar)
            {
                Console.WriteLine("Seleccione una opción:");
                Console.WriteLine("1. Agregar viaje");
                Console.WriteLine("2. Mostrar viajes");
                Console.WriteLine("3. Actualizar un viaje");
                Console.WriteLine("4. Eliminar viaje");
                Console.WriteLine("5. Exportar");
                Console.WriteLine("6. Salir");

                int opcion;
                if (int.TryParse(Console.ReadLine(), out opcion) && Enum.IsDefined(typeof(MenuOpciones), opcion))
                {
                    MenuOpciones seleccion = (MenuOpciones)opcion;
                    switch (seleccion)
                    {
                        case MenuOpciones.Agregar:
                            acciones.Agregar();
                            break;
                        case MenuOpciones.Mostrar:
                            acciones.Mostrar();
                            break;
                        case MenuOpciones.Actualizar:
                            acciones.ActualizarViaje();
                            break;
                        case MenuOpciones.Eliminar:
                            acciones.EliminarViaje();
                            break;
                        case MenuOpciones.ExportarExcel:
                            e.Exportar(acciones.obtenerLista());
                            break;
                        case MenuOpciones.Salir:
                            continuar = false;
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                }
            }
        }

    }

}
