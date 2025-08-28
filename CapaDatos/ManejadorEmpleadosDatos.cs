using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace CapaDatos
{
    public class ManejadorEmpleadosDatos

    {
        
        // Declara la variable 'rutaArchivo' aquí, a nivel de clase.
        private readonly string rutaArchivo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "empleados.txt");
        // Con esto, todos los métodos de esta clase podrán usarla.
        public void GuardarEmpleado(string codigo, string nombre, string apellido, int edad, string cargo, double salarioBase)
        {
            // Usa el símbolo de tubería (|) como separador.
            string linea = $"{codigo}|{nombre}|{apellido}|{edad}|{cargo}|{salarioBase}";
            File.AppendAllText(rutaArchivo, linea + Environment.NewLine);
        }
        public List<string> ObtenerTodosLosEmpleados()
        {
            if (File.Exists(rutaArchivo))
            {
                return File.ReadAllLines(rutaArchivo).ToList();
            }
            return new List<string>();
        }

        public string BuscarEmpleado(string codigo)
        {
            if (File.Exists(rutaArchivo))
            {
                foreach (var linea in File.ReadLines(rutaArchivo))
                {
                    // Busca la línea que empiece con el código y el separador correcto.
                    if (linea.StartsWith(codigo + "|"))
                    {
                        return linea;
                    }
                }
            }
            return null;
        }
    
    }
}
