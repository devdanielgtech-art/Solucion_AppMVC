using System;
using System.Windows.Forms;
using AppMVC.Controller;

namespace AppMVC.View
{
    public partial class Form1 : Form
    {
        EstudianteController controller = new EstudianteController();

        public Form1()
        {
            InitializeComponent();
        }

        // carga formulario
        private void Form1_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        // Refrescar el DataGridView
        private void CargarDatos()
        {
            try
            {
                dataGridView2.DataSource = null; // Limpiar primero
                dataGridView2.DataSource = controller.Listar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message);
            }
        }

        // botón de insertar
        private void insertar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Error. Debe ingresar el nombre.");
                return;
            }

            // Guarda a través del controlador
            bool resultado = controller.Guardar(txtNombre.Text, txtEdad.Text);

            if (resultado)
            {
                MessageBox.Show("Registro insertado correctamente.");

                // Limpia campos
                txtNombre.Clear();
                txtEdad.Clear();

                // Actualiza la tabla
                CargarDatos();
            }
            else
            {
                MessageBox.Show("Error: La edad debe ser un número válido.");
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e) { }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}