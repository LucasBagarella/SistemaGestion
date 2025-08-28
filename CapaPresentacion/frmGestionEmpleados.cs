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
    public partial class frmGestionEmpleados : Form
    {
        public frmGestionEmpleados()
        {
            InitializeComponent();
        }

        private void txtCodigo_TextChanged(object sender, EventArgs e)
        {

        }

        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            // 1. Obtener los datos de los TextBox
            string codigo = txtCodigo.Text;
            string nombre = txtNombre.Text;
            string apellido = txtApellido.Text;
            int edad = int.Parse(txtEdad.Text);
            string cargo = txtCargo.Text;
            double salarioBase = double.Parse(txtSalarioBase.Text);
            // 2. Crear una instancia de la clase de la capa de negocio
            GestionEmpleadosNegocio gestionEmpleados = new GestionEmpleadosNegocio();
            // 3. Llamar al método de la capa de negocio para registrar el empleado
            gestionEmpleados.RegistrarEmpleado(codigo, nombre, apellido, edad, cargo, salarioBase);
            // 4. Mostrar un mensaje de confirmación
            MessageBox.Show("Empleado registrado exitosamente.");
            // 5. Limpiar los TextBox para una nueva entrada
            txtCodigo.Text = "";
            txtNombre.Text = "";
            txtApellido.Text = "";
            txtEdad.Text = "";
            txtCargo.Text = "";
            txtSalarioBase.Text = "";


        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            string codigoBuscado = txtCodigo.Text.Trim();

            if (string.IsNullOrEmpty(codigoBuscado))
            {
                MessageBox.Show("Por favor, ingrese un código de empleado para buscar.");
                return;
            }

            // Instanciar la capa de negocio
            GestionEmpleadosNegocio gestionEmpleados = new GestionEmpleadosNegocio();

            // Obtener la lista de empleados desde la capa de negocio
            List<string> listaEmpleados = gestionEmpleados.ObtenerEmpleados();

            if (listaEmpleados == null || listaEmpleados.Count == 0)
            {
                MessageBox.Show("No hay empleados registrados.");
                return;
            }

            // Filtrar empleado por código
            var empleadoFiltrado = listaEmpleados
                .Where(linea => linea.StartsWith(codigoBuscado + "|"))
                .Select(linea =>
                {
                    string[] datos = linea.Split('|');

                    if (datos.Length < 6) return null; // Evita errores de índice

                    return new
                    {
                        Codigo = datos[0],
                        Nombre = datos[1],
                        Apellido = datos[2],
                        Edad = datos[3],
                        Cargo = datos[4],
                        SalarioBase = datos[5]
                    };
                })
                .Where(x => x != null)
                .ToList();

            // Mostrar resultados en DataGridView
            if (empleadoFiltrado.Any())
            {
                dgvVer.DataSource = empleadoFiltrado;
            }
            else
            {
                MessageBox.Show("Empleado no encontrado.");
            }
        }



    }
}

