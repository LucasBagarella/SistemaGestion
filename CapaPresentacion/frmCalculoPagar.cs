using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using PagaNegocio;

namespace CapaPresentacion
{
    public partial class frmCalculoPagar : Form
    {
        public frmCalculoPagar()
        {
            InitializeComponent();
        }

        private void txtCodigoEmpleado_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        protected void btnCalcular_Click(object sender, EventArgs e)
        {
            //obtener el codigo del empleado
            string codigo = txtCodigoEmpleado.Text;
            //crear una instancia de la clase de la capa de negocio
            CalculadoraNominaNegocio calculadora = new CalculadoraNominaNegocio();

            //llamar el metodo que realiza el calculo y guarda la información
            var resultado = calculadora.CalcularYGuardarSalario(codigo);

            //mostrar los resultados en los labels
            lblSalud.Text = resultado.salud.ToString("C");
            lblPension.Text = resultado.pension.ToString("C"); // C para formato moneda
            lblAuxilio.Text = resultado.auxilio.ToString("C");
            lblSalarioNeto.Text = resultado.neto.ToString("C");

        }

        private void btnBuscarEmpleado_Click(object sender, EventArgs e)
        {
            string codigo = txtCodigoEmpleado.Text;

            // instancia de la clase de negocio de gestion de empleados

            GestionEmpleadosNegocio gestionEmpleados = new GestionEmpleadosNegocio();
            string empleadoEncontrado = gestionEmpleados.ObtenerPorCodigo(codigo);

            if (empleadoEncontrado != null)
            {
                // El formato de la línea es "codigo|nombre|apellido|edad|cargo|salariobase"
                string[] datos = empleadoEncontrado.Split('|');

                // mostrar datos en la interfaz
                lblNombre.Text = "Nombre: " + datos[1];
                lblApellido.Text = "Apellido: " + datos[2];
                lblCargo.Text = "Cargo: " + datos[4];
                lblSalarioBase.Text = "Salario Base: " + datos[5];

                // habilitar el boton de calcular una vez el empleado sea encontrado

                btnCalcular.Enabled = true;
            }
            else {
                MessageBox.Show("Empleado no encontrado. Verifique el código.");
                // Limpiar y deshabilitar si no se encuentra
                lblNombre.Text = "";
                lblApellido.Text = "";
                lblCargo.Text = "";
                lblSalarioBase.Text = "";
                btnCalcular.Enabled = false;
            }


        }
        }
}
