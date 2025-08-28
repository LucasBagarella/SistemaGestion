using CapaDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PagaNegocio
{
    public class GestionNominaNegocio
    {
        private ManejadorNominaDatos _datosNomina;

        public GestionNominaNegocio()
        {
            _datosNomina = new ManejadorNominaDatos();
        }
        public List<string> ObtenerTodaLaNomina()
        {
            return _datosNomina.ObtenerTodaLaNomina();
        }

        public (double totalNomina, double totalSalud, double totalPension, double totalTransporte) CalcularTotales()
        {
            // Obtener la nómina completa como una lista de strings
            List<string> listaNomina = ObtenerTodaLaNomina();

            double totalNomina = 0;
            double totalSalud = 0;
            double totalPension = 0;
            double totalTransporte = 0;

            foreach (string linea in listaNomina)
            {
                // El formato de la línea es: "codigo|deduccion_salud|deduccion_pension|auxilio_transporte|salario_neto"
                string[] datos = linea.Split('|');

                totalSalud += double.Parse(datos[1]);
                totalPension += double.Parse(datos[2]);
                totalTransporte += double.Parse(datos[3]);
                totalNomina += double.Parse(datos[4]);
            }
            return (totalNomina, totalSalud, totalPension, totalTransporte);

        }

    }
}
