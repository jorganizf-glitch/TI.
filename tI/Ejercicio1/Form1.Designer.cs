namespace Ejercicio1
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtNombre = new TextBox();
            txtCarne = new TextBox();
            txtNotas = new TextBox();
            txtPosicion = new TextBox();
            dataGridDatos = new DataGridView();
            btnInicio = new Button();
            btnFInal = new Button();
            btnMedio = new Button();
            btnEliminar = new Button();
            btnBuscar = new Button();
            button6 = new Button();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridDatos).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(251, 39);
            label1.Name = "label1";
            label1.Size = new Size(104, 15);
            label1.TabIndex = 0;
            label1.Text = "Datos por registro ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 88);
            label2.Name = "label2";
            label2.Size = new Size(51, 15);
            label2.TabIndex = 1;
            label2.Text = "Nombre";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 127);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 2;
            label3.Text = "Carne";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 164);
            label4.Name = "label4";
            label4.Size = new Size(33, 15);
            label4.TabIndex = 3;
            label4.Text = "Nota";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 202);
            label5.Name = "label5";
            label5.Size = new Size(55, 15);
            label5.TabIndex = 4;
            label5.Text = "posicion ";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(69, 80);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(305, 23);
            txtNombre.TabIndex = 5;
            // 
            // txtCarne
            // 
            txtCarne.Location = new Point(69, 119);
            txtCarne.Name = "txtCarne";
            txtCarne.Size = new Size(305, 23);
            txtCarne.TabIndex = 6;
            // 
            // txtNotas
            // 
            txtNotas.Location = new Point(69, 156);
            txtNotas.Name = "txtNotas";
            txtNotas.Size = new Size(305, 23);
            txtNotas.TabIndex = 7;
            // 
            // txtPosicion
            // 
            txtPosicion.Location = new Point(69, 194);
            txtPosicion.Name = "txtPosicion";
            txtPosicion.Size = new Size(305, 23);
            txtPosicion.TabIndex = 8;
            // 
            // dataGridDatos
            // 
            dataGridDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridDatos.Location = new Point(12, 270);
            dataGridDatos.Name = "dataGridDatos";
            dataGridDatos.Size = new Size(343, 168);
            dataGridDatos.TabIndex = 9;
            // 
            // btnInicio
            // 
            btnInicio.Location = new Point(393, 262);
            btnInicio.Name = "btnInicio";
            btnInicio.Size = new Size(94, 23);
            btnInicio.TabIndex = 10;
            btnInicio.Text = "insertar inicio ";
            btnInicio.UseVisualStyleBackColor = true;
            btnInicio.Click += btnInicio_Click;
            // 
            // btnFInal
            // 
            btnFInal.Location = new Point(393, 308);
            btnFInal.Name = "btnFInal";
            btnFInal.Size = new Size(94, 23);
            btnFInal.TabIndex = 11;
            btnFInal.Text = "insertar Final ";
            btnFInal.UseVisualStyleBackColor = true;
            btnFInal.Click += btnFInal_Click;
            // 
            // btnMedio
            // 
            btnMedio.Location = new Point(393, 359);
            btnMedio.Name = "btnMedio";
            btnMedio.Size = new Size(94, 23);
            btnMedio.TabIndex = 12;
            btnMedio.Text = "insertar Medio";
            btnMedio.UseVisualStyleBackColor = true;
            btnMedio.Click += btnMedio_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(533, 262);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 13;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(533, 308);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 23);
            btnBuscar.TabIndex = 14;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // button6
            // 
            button6.Location = new Point(533, 359);
            button6.Name = "button6";
            button6.Size = new Size(75, 23);
            button6.TabIndex = 15;
            button6.Text = "Salir";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(410, 179);
            label6.Name = "label6";
            label6.Size = new Size(0, 15);
            label6.TabIndex = 17;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(620, 450);
            Controls.Add(label6);
            Controls.Add(button6);
            Controls.Add(btnBuscar);
            Controls.Add(btnEliminar);
            Controls.Add(btnMedio);
            Controls.Add(btnFInal);
            Controls.Add(btnInicio);
            Controls.Add(dataGridDatos);
            Controls.Add(txtPosicion);
            Controls.Add(txtNotas);
            Controls.Add(txtCarne);
            Controls.Add(txtNombre);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += form1_load;
            ((System.ComponentModel.ISupportInitialize)dataGridDatos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtNombre;
        private TextBox txtCarne;
        private TextBox txtNotas;
        private TextBox txtPosicion;
        private DataGridView dataGridDatos;
        private Button btnInicio;
        private Button btnFInal;
        private Button btnMedio;
        private Button btnEliminar;
        private Button btnBuscar;
        private Button button6;
        private Label label6;
    }
}
