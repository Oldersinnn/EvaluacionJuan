using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvaluacionJuan
{
    internal class Viajes
    {
        public Viajes()
        {
        }

        public Viajes(string destino, string pais, int duracionDias, double costo, DateTime fechaSalida)
        {
            Destino = destino;
            Pais = pais;
            DuracionDias = duracionDias;
            Costo = costo;
            FechaSalida = fechaSalida;
        }

        public string Destino { get; set; }
        public string Pais { get; set; }

        public int DuracionDias { get; set; }

        public double Costo { get; set; }

        public DateTime FechaSalida { get; set; }

    }

}
