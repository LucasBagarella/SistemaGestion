using CapaDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace PagaNegocio
{
    public class GestionEmpleadosNegocio
    {
        // Se crea una instancia de la clase de la capa de datos.
        // Esto permite que la capa de negocio "llame" a los métodos de la capa de datos.
        private ManejadorEmpleadosDatos _datos;
        public GestionEmpleadosNegocio()
        {
            _datos = new ManejadorEmpleadosDatos();
        }
        public void RegistrarEmpleado(string codigo, string nombre, string apellido, int edad, string cargo, double salarioBase)
        {
            // Llama al método de la capa de datos para guardar el empleado.
            _datos.GuardarEmpleado(codigo, nombre, apellido, edad, cargo, salarioBase);
        }
        public List<string> ObtenerEmpleados()
        {
            // Llama al método de la capa de datos para obtener todos los empleados.
            return _datos.ObtenerTodosLosEmpleados();
        }
        public string ObtenerPorCodigo(string codigo)
        {
            // Llama al método de la capa de datos para buscar un empleado.
            return _datos.BuscarEmpleado(codigo);
        }
    }
}
