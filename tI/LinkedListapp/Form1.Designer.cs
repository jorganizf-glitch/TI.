namespace LinkedListapp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            dataGridView1 = new DataGridView();
            btnInicio = new Button();
            BtnMedio = new Button();
            BtnBuscar = new Button();
            btnFinal = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            pcImagen = new PictureBox();
            btnAgregar = new Button();
            label1 = new Label();
            txtNombreImagen = new TextBox();
            txtTamaño = new TextBox();
            txtResolucion = new TextBox();
            txtFormato = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcImagen).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 283);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(470, 220);
            dataGridView1.TabIndex = 0;
            // 
            // btnInicio
            // 
            btnInicio.Location = new Point(571, 220);
            btnInicio.Name = "btnInicio";
            btnInicio.Size = new Size(75, 23);
            btnInicio.TabIndex = 1;
            btnInicio.Text = "Inicio";
            btnInicio.UseVisualStyleBackColor = true;
            btnInicio.Click += btnInicio_Click;
            // 
            // BtnMedio
            // 
            BtnMedio.Location = new Point(571, 258);
            BtnMedio.Name = "BtnMedio";
            BtnMedio.Size = new Size(75, 23);
            BtnMedio.TabIndex = 2;
            BtnMedio.Text = "Medio";
            BtnMedio.UseVisualStyleBackColor = true;
            BtnMedio.Click += BtnMedio_Click;
            // 
            // BtnBuscar
            // 
            BtnBuscar.Location = new Point(571, 303);
            BtnBuscar.Name = "BtnBuscar";
            BtnBuscar.Size = new Size(75, 23);
            BtnBuscar.TabIndex = 3;
            BtnBuscar.Text = "Buscar";
            BtnBuscar.UseVisualStyleBackColor = true;
            BtnBuscar.Click += BtnBuscar_Click;
            // 
            // btnFinal
            // 
            btnFinal.Location = new Point(665, 220);
            btnFinal.Name = "btnFinal";
            btnFinal.Size = new Size(75, 23);
            btnFinal.TabIndex = 4;
            btnFinal.Text = "Final";
            btnFinal.UseVisualStyleBackColor = true;
            btnFinal.Click += btnFinal_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(665, 268);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 5;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(665, 303);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 23);
            btnLimpiar.TabIndex = 6;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // pcImagen
            // 
            pcImagen.Location = new Point(12, 59);
            pcImagen.Name = "pcImagen";
            pcImagen.Size = new Size(180, 106);
            pcImagen.SizeMode = PictureBoxSizeMode.StretchImage;
            pcImagen.TabIndex = 7;
            pcImagen.TabStop = false;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(12, 191);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(108, 23);
            btnAgregar.TabIndex = 8;
            btnAgregar.Text = "Agregar Imagen";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(298, 18);
            label1.Name = "label1";
            label1.Size = new Size(122, 15);
            label1.TabIndex = 9;
            label1.Text = "Metadatos de Imagen";
            // 
            // txtNombreImagen
            // 
            txtNombreImagen.Location = new Point(322, 55);
            txtNombreImagen.Name = "txtNombreImagen";
            txtNombreImagen.Size = new Size(343, 23);
            txtNombreImagen.TabIndex = 10;
            // 
            // txtTamaño
            // 
            txtTamaño.Location = new Point(322, 84);
            txtTamaño.Name = "txtTamaño";
            txtTamaño.Size = new Size(343, 23);
            txtTamaño.TabIndex = 11;
            // 
            // txtResolucion
            // 
            txtResolucion.Location = new Point(322, 113);
            txtResolucion.Name = "txtResolucion";
            txtResolucion.Size = new Size(343, 23);
            txtResolucion.TabIndex = 12;
            // 
            // txtFormato
            // 
            txtFormato.Location = new Point(323, 142);
            txtFormato.Name = "txtFormato";
            txtFormato.Size = new Size(342, 23);
            txtFormato.TabIndex = 13;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(198, 59);
            label2.Name = "label2";
            label2.Size = new Size(122, 15);
            label2.TabIndex = 15;
            label2.Text = "Nombre de la Imagen";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(198, 87);
            label3.Name = "label3";
            label3.Size = new Size(50, 15);
            label3.TabIndex = 16;
            label3.Text = "Tamaño";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(198, 113);
            label4.Name = "label4";
            label4.Size = new Size(65, 15);
            label4.TabIndex = 17;
            label4.Text = "Resolucion";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(199, 143);
            label5.Name = "label5";
            label5.Size = new Size(52, 15);
            label5.TabIndex = 18;
            label5.Text = "Formato";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 515);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtFormato);
            Controls.Add(txtResolucion);
            Controls.Add(txtTamaño);
            Controls.Add(txtNombreImagen);
            Controls.Add(label1);
            Controls.Add(btnAgregar);
            Controls.Add(pcImagen);
            Controls.Add(btnLimpiar);
            Controls.Add(btnEliminar);
            Controls.Add(btnFinal);
            Controls.Add(BtnBuscar);
            Controls.Add(BtnMedio);
            Controls.Add(btnInicio);
            Controls.Add(dataGridView1);
            DoubleBuffered = true;
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcImagen).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnInicio;
        private Button BtnMedio;
        private Button BtnBuscar;
        private Button btnFinal;
        private Button btnEliminar;
        private Button btnLimpiar;
        private PictureBox pcImagen;
        private Button btnAgregar;
        private Label label1;
        private TextBox txtNombreImagen;
        private TextBox txtTamaño;
        private TextBox txtResolucion;
        private TextBox txtFormato;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}
