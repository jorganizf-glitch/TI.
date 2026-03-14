using System.Runtime.InteropServices.ObjectiveC;

namespace Ejercicio1
{
    public partial class Form1 : Form
    {
        ListaEnlazada lista = new ListaEnlazada();

        public Form1()
        {
            InitializeComponent();

        }

        private void form1_load(object sender, EventArgs e)
        {

            dataGridDatos.ColumnCount = 3;

            dataGridDatos.Columns[0].Name = "Nombre";
            dataGridDatos.Columns[1].Name = "Carne";
            dataGridDatos.Columns[2].Name = "Nota";

        }
        void MostrarDatos()
        {
            dataGridDatos.Rows.Clear();

            Nodo actual = lista.cabeza;

            while (actual != null)
            {
                dataGridDatos.Rows.Add(
                    actual.Nombre,
                    actual.Carne,
                    actual.Nota
                );
                actual = actual.Siguiente;
            }
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            lista.InsertarInicio(
        txtNombre.Text,
        txtCarne.Text,
        double.Parse(txtNotas.Text)
    );

            MostrarDatos();

            txtNombre.Clear();
            txtCarne.Clear();
            txtNotas.Clear();
            txtPosicion.Clear();
            
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }

        private void btnFInal_Click(object sender, EventArgs e)
        {
            lista.InsertarFinal(
        txtNombre.Text,
        txtCarne.Text,
        double.Parse(txtNotas.Text)
    );

            MostrarDatos();

            txtNombre.Clear();
            txtCarne.Clear();
            txtNotas.Clear();
            txtPosicion.Clear();
            

        }

        private void btnMedio_Click(object sender, EventArgs e)
        {
            int posicion = int.Parse(txtPosicion.Text);

            lista.InsertarPosicion(
                txtNombre.Text,
                txtCarne.Text,
                double.Parse(txtNotas.Text),
                posicion
            );

            MostrarDatos();

            txtNombre.Clear();
            txtCarne.Clear();
            txtNotas.Clear();
            txtPosicion.Clear();
          
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            lista.Eliminar(txtCarne.Text);

            MostrarDatos();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            Nodo encontrado = lista.Buscar(txtCarne.Text);

            if (encontrado != null)
            {
                txtNombre.Text = encontrado.Nombre;
                txtNotas.Text = encontrado.Nota.ToString();
            }
            else
            {
                MessageBox.Show("Registro no encontrado");
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
    }
}
