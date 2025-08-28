using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void gestionEmpleadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmGestionEmpleados Empleado = new frmGestionEmpleados();
            Empleado.MdiParent = this;
            Empleado.Show();
        }

        private void gestionNominaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmGestionNomina nomina = new frmGestionNomina();
            nomina.MdiParent = this;
            nomina.Show();
        }

        private void listaEmpleadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListado lista = new frmListado();
            lista.MdiParent = this;
            lista.Show();
        }

        private void calculoAPagarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCalculoPagar Pagar = new frmCalculoPagar();
            Pagar.MdiParent = this;
            Pagar.Show();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
