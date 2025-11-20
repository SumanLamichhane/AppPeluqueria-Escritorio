using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoPelu
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void ServicioControlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void PrincipalLabel_Click(object sender, EventArgs e)
        {
            Form1 formPrincipal = Application.OpenForms["Form1"] as Form1;

            if (formPrincipal != null)
            {
                formPrincipal.Show();
            }

            this.Close();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void CerrarSesionLabel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void accionesEditarCortePeinadoLabel_Click(object sender, EventArgs e)
        {
            Form3 nuevaVentana = new Form3();

            // Mostrar la nueva ventana
            nuevaVentana.Show();

            // Ocultar el formulario actual (opcional)
            this.Hide();
        }
    }
}
