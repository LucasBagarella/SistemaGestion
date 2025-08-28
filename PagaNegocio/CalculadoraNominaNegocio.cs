using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;

namespace PagaNegocio
{
    public class CalculadoraNominaNegocio
    {
        private ManejadorNominaDatos _datosNomina;
        private GestionEmpleadosNegocio _gestionEmpleados; // Necesita una instancia para buscar el empleado

        public CalculadoraNominaNegocio()
        {
            _datosNomina = new ManejadorNominaDatos();
            _gestionEmpleados = new GestionEmpleadosNegocio();
        }
        public (double salud, double pension, double auxilio, double neto) CalcularYGuardarSalario(string codigo)
        {
            // 1. Buscar el empleado para obtener su salario base
            string empleadoData = _gestionEmpleados.ObtenerPorCodigo(codigo);
            if (empleadoData == null)
            {
                return (0, 0, 0, 0); // O manejar el error de otra forma
            }
            string[] datos = empleadoData.Split('|');
            double salarioBase = double.Parse(datos[5]);

            // 2. Aplicar las reglas de negocio
            double deduccionSalud = salarioBase * 0.04;
            double deduccionPension = salarioBase * 0.04;

            double auxilioTransporte = 0;
            // Un salario mínimo en Colombia es de $1.300.000 (dato de referencia)
            const double salarioMinimo = 1300000;
            if (salarioBase < 2 * salarioMinimo)
            {
                auxilioTransporte = 200000;
            }
            double salarioNeto = salarioBase - deduccionSalud - deduccionPension + auxilioTransporte;

            // 3. Guardar el cálculo en el archivo de nómina
            _datosNomina.GuardarNomina(codigo, deduccionSalud, deduccionPension, auxilioTransporte, salarioNeto);

            // 4. Devolver los resultados a la capa de presentación
            return (deduccionSalud, deduccionPension, auxilioTransporte, salarioNeto);
        }
    }
}
