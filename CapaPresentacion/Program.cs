using CapaPresentacion;
using SistemaGestion.CapaPresentacion;
using System;
using System.Windows.Forms;

namespace SistemaGestion
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Mostrar el formulario de inicio de sesión primero
            using (frmInicio inicioForm = new frmInicio())
            {
                if (inicioForm.ShowDialog() == DialogResult.OK)
                {
                    // Si la autenticación es exitosa, mostrar el formulario principal
                    Application.Run(new frmPrincipal());
                }
                else
                {
                    // Si se cancela el login, cerrar la aplicación
                    Application.Exit();
                }
            }
        }
    }
}
