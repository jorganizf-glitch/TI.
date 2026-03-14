namespace LinkedListapp
{
    public partial class Form1 : Form
    {
        LinkedList<Metadatos> listaMetadatos = new LinkedList<Metadatos>();
        void Mostrar()
        {
            dataGridView1.DataSource = null;

            var lista = listaMetadatos.ToList();

            dataGridView1.DataSource = lista;
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            Metadatos m = new Metadatos()
            {
                NombreImagen = txtNombreImagen.Text,
                Tamaño = txtTamaño.Text,
                Resolucion = txtResolucion.Text,

                Formato = txtFormato.Text
            };

            listaMetadatos.AddFirst(m);

            Mostrar();

        }


        private void btnAgregar_Click(object sender, EventArgs e)
        {
            OpenFileDialog abrir = new OpenFileDialog();
            abrir.Filter = "Imagenes|*.jpg;*.png;*.jpeg";

            if (abrir.ShowDialog() == DialogResult.OK)
            {
                pcImagen.Image = Image.FromFile(abrir.FileName);
                txtNombreImagen.Text = System.IO.Path.GetFileName(abrir.FileName);
            }
        }

        private void BtnMedio_Click(object sender, EventArgs e)
        {

            Metadatos m = new Metadatos()
            {
                NombreImagen = txtNombreImagen.Text,
                Tamaño = txtTamaño.Text,
                Resolucion = txtResolucion.Text,
                Formato = txtFormato.Text
            };

            int mitad = listaMetadatos.Count / 2;

            LinkedListNode<Metadatos> nodo = listaMetadatos.First;

            for (int i = 0; i < mitad - 1; i++)
            {
                nodo = nodo.Next;
            }

            listaMetadatos.AddAfter(nodo, m);

            Mostrar();
        }

        private void btnFinal_Click(object sender, EventArgs e)
        {
            Metadatos m = new Metadatos()
            {
                NombreImagen = txtNombreImagen.Text,
                Tamaño = txtTamaño.Text,
                Resolucion = txtResolucion.Text,
                Formato = txtFormato.Text
            };

            listaMetadatos.AddLast(m);

            Mostrar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombreImagen.Text;

            foreach (Metadatos m in listaMetadatos)
            {
                if (m.NombreImagen == nombre)
                {
                    listaMetadatos.Remove(m);
                    break;
                }
            }

            Mostrar();
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombreImagen.Text;

            foreach (Metadatos m in listaMetadatos)
            {
                if (m.NombreImagen == nombre)
                {
                    MessageBox.Show("Imagen encontrada\nResolución: " + m.Resolucion);
                    return;
                }
            }

            MessageBox.Show("No encontrado");
      
        }



    }
}
