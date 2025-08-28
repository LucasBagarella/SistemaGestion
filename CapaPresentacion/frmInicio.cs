using System;
using System.Windows.Forms;

namespace SistemaGestion.CapaPresentacion
{
    public partial class frmInicio : Form
    {
        public frmInicio()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            ValidarUsuario();
        }

        private void ValidarUsuario()
        {
            string usuario = txtUsuario.Text.Trim();
            string contraseña = txtContraseña.Text;

            // Validación simple - puedes modificar estos valores
            if (usuario == "admin" && contraseña == "1234")
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else if (usuario == "user" && contraseña == "user123")
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos", "Error de autenticación",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtContraseña.Text = "";
                txtUsuario.Focus();
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void txtContraseña_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                ValidarUsuario();
                e.Handled = true;
            }
        }

        private void txtUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                txtContraseña.Focus();
                e.Handled = true;
            }
        }

        private void frmInicio_Load(object sender, EventArgs e)
        {

        }
    }
}
