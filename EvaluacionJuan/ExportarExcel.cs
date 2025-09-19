using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClosedXML.Excel;

namespace EvaluacionJuan
{
    internal class ExportarExcel
    {
        Viajes v = new Viajes();
        Acciones a = new Acciones();
        public void Exportar(List<Viajes> lista)
        {
            using (var workbook = new XLWorkbook())
            {
               
                var worksheet = workbook.Worksheets.Add("Viajes");
                string ruta = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + @"\Viajes.xlsx";
                // Encabezados
                worksheet.Cell(1, 1).Value = "Destino";
                worksheet.Cell(1, 2).Value = "Pais";
                worksheet.Cell(1, 3).Value = "Duracion (dias)";
                worksheet.Cell(1, 4).Value = "Costo";
                worksheet.Cell(1, 5).Value = "Fecha de Salida";

                // Datos
                for (int i = 0; i < lista.Count; i++)
                {
                    worksheet.Cell(i + 2, 1).Value = lista[i].Destino;
                    worksheet.Cell(i + 2, 2).Value = lista[i].Pais;
                    worksheet.Cell(i + 2, 3).Value = lista[i].DuracionDias;
                    worksheet.Cell(i + 2, 4).Value = lista[i].Costo;
                    worksheet.Cell(i + 2, 5).Value = lista[i].FechaSalida;
                }

                workbook.SaveAs(ruta);
            }
        }

    }

   
}
