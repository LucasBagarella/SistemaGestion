using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using PagaNegocio;

namespace CapaPresentacion
{
    public partial class frmListado : Form
    {
        public frmListado()
        {
            InitializeComponent();
            this.Load += frmListado_Load; // asegura que el Load dispare este método
        }

        // POCO para enlazar al DataGridView (más claro que tipos anónimos)
        private class EmpleadoRow
        {
            public string Codigo { get; set; }
            public string Nombre { get; set; }
            public string Apellido { get; set; }
            public int Edad { get; set; }
            public string Cargo { get; set; }
            public double SalarioBase { get; set; }
        }

        private void frmListado_Load(object sender, EventArgs e)
        {
            GestionEmpleadosNegocio negocio = new GestionEmpleadosNegocio();
            List<string> listaEmpleados = negocio.ObtenerEmpleados() ?? new List<string>();

            var empleados = new List<EmpleadoRow>();
            var errores = new List<string>();

            for (int i = 0; i < listaEmpleados.Count; i++)
            {
                string linea = listaEmpleados[i];

                if (string.IsNullOrWhiteSpace(linea)) continue; // salta líneas en blanco

                string[] datos = linea.Split('|');

                // valida cantidad de columnas
                if (datos.Length < 6)
                {
                    errores.Add($"Línea {i + 1}: columnas {datos.Length}/6 -> \"{linea}\"");
                    continue;
                }

                // (opcional) salta encabezado si vino en el archivo
                if (i == 0 && datos[0].Trim().Equals("Codigo", StringComparison.OrdinalIgnoreCase))
                    continue;

                // limpia espacios
                for (int c = 0; c < datos.Length; c++)
                    datos[c] = datos[c]?.Trim();

                // parseos seguros
                if (!int.TryParse(datos[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out int edad))
                {
                    errores.Add($"Línea {i + 1}: Edad inválida -> \"{datos[3]}\"");
                    continue;
                }

                // intenta con InvariantCulture y, si falla, con cultura actual (coma/punto)
                if (!double.TryParse(datos[5], NumberStyles.Any, CultureInfo.InvariantCulture, out double salario) &&
                    !double.TryParse(datos[5], NumberStyles.Any, CultureInfo.CurrentCulture, out salario))
                {
                    errores.Add($"Línea {i + 1}: Salario inválido -> \"{datos[5]}\"");
                    continue;
                }

                empleados.Add(new EmpleadoRow
                {
                    Codigo = datos[0],
                    Nombre = datos[1],
                    Apellido = datos[2],
                    Edad = edad,
                    Cargo = datos[4],
                    SalarioBase = salario
                });
            }

            dgvListado.AutoGenerateColumns = true;
            dgvListado.DataSource = null;              // “reset” por si ya tenía datos
            dgvListado.DataSource = empleados;         // carga los válidos

            if (empleados.Count == 0)
            {
                MessageBox.Show("No hay empleados válidos para mostrar.");
            }
         
        }

        private void dgvListado_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
