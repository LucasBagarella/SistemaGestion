using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Linq; // Es necesario para el método .Select() y .ToList()
using PagaNegocio; // 


namespace CapaPresentacion
{
    public partial class frmGestionNomina : Form
    {
        public frmGestionNomina()
        {
            InitializeComponent();
        }
        private void frmGestionNomina_load(object sender, EventArgs e)
        {
            CargarNomina();
        }
        private void CargarNomina()
        {
            // Crear una instancia de la clase de negocio para acceder a sus métodos
            GestionNominaNegocio negocioNomina = new GestionNominaNegocio();

            // Obtiene la lista de nómina como strings del archivo de texto
            var totales = negocioNomina.CalcularTotales();
            //lblNomina.Text = totalex  s.totalNomina.ToString("C"); // "C" es para formato de moneda
            //lblSalud.Text = totales.totalSalud.ToString("C");
            //lblPension.Text = totales.totalPension.ToString("C");
            //lblAuxilio.Text = totales.totalTransporte.ToString("C");

            // cargar la nomina en el datagridview

            List<string> listaNomina = negocioNomina.ObtenerTodaLaNomina();
            if (listaNomina.Any())
            {
                var nominas = listaNomina.Select(linea => {
                    string[] datos = linea.Split('|');
                    return new
                    {
                        Codigo = datos[0],
                        DeduccionSalud = double.Parse(datos[1]),
                        DeduccionPension = double.Parse(datos[2]),
                        AuxilioTransporte = double.Parse(datos[3]),
                        SalarioNeto = double.Parse(datos[4])
                    };
                }).ToList();

                dgvNomina.DataSource = nominas;
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string codigoBuscado = txtCodigoEmpleado.Text.Trim();

            if (string.IsNullOrEmpty(codigoBuscado))
            {
                MessageBox.Show("Por favor, ingrese un código de empleado para buscar.");
                return;
            }

            // Usamos la lógica de negocio para obtener la lista completa
            GestionNominaNegocio negocioNomina = new GestionNominaNegocio();
            List<string> listaNomina = negocioNomina.ObtenerTodaLaNomina();

            // Filtramos para obtener solo la nómina del empleado buscado
            var nominaFiltrada = listaNomina
                .Where(linea => linea.StartsWith(codigoBuscado + "|"))
                .Select(linea =>
                {
                    string[] datos = linea.Split('|');
                    return new
                    {
                        Codigo = datos[0],
                        DeduccionSalud = double.Parse(datos[1]),
                        DeduccionPension = double.Parse(datos[2]),
                        AuxilioTransporte = double.Parse(datos[3]),
                        SalarioNeto = double.Parse(datos[4])
                    };
                })
                .ToList();

            // Si se encuentra, mostramos en el DataGridView
            if (nominaFiltrada.Any())
            {
                dgvNomina.DataSource = nominaFiltrada;
            }
            else
            {
                MessageBox.Show("Nómina no encontrada para este empleado.");
            }
        }
    }
}
