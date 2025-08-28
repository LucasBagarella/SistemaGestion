using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace CapaDatos
{
    public class ManejadorNominaDatos
    {
        public void GuardarNomina(string codigo, double deduccionSalud, double deduccionPension, double auxilioTransporte, double salarioNeto)
        {
            // El formato será: "codigo|deduccion_salud|deduccion_pension|auxilio_transporte|salario_neto"
            string linea = $"{codigo}|{deduccionSalud}|{deduccionPension}|{auxilioTransporte}|{salarioNeto}";
            File.AppendAllText("nomina.txt", linea + Environment.NewLine);
        }
        public List<string> ObtenerTodaLaNomina()
        {
            if (File.Exists("nomina.txt"))
            {
                return File.ReadAllLines("nomina.txt").ToList();
            }
            return new List<string>();
        }
    }   
}
