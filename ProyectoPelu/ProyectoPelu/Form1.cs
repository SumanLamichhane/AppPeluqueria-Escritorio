namespace ProyectoPelu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            InitializeComponent();


        }

        private void BarraLateralPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void GestionCitasLabel_Click(object sender, EventArgs e)
        {

        }

        private void GestionServiciosLabel_Click(object sender, EventArgs e)
        {
            Form2 nuevaVentana = new Form2();

            // Mostrar la nueva ventana
            nuevaVentana.Show();

            // Ocultar el formulario actual (opcional)
            this.Hide();
        }

        private void CerrarSesionLabel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
