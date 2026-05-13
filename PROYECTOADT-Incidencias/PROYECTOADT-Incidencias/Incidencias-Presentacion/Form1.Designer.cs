namespace Incidencias_Presentacion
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
            btnModificar = new Button();
            btnBorrar = new Button();
            btnOrdenar = new Button();
            btnFiltrar = new Button();
            btnExportar = new Button();
            dataGridView1 = new DataGridView();
            cmbCategoria = new ComboBox();
            cmbUrgencia = new ComboBox();
            cmbUbicacion = new ComboBox();
            cmbOrdenar = new ComboBox();
            lbCategoria = new Label();
            lbUrgencia = new Label();
            lbUbicacion = new Label();
            lbOrdenar = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(12, 434);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(86, 42);
            btnModificar.TabIndex = 0;
            btnModificar.Text = "Guardar Cambios";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnBorrar
            // 
            btnBorrar.Location = new Point(104, 434);
            btnBorrar.Name = "btnBorrar";
            btnBorrar.Size = new Size(86, 42);
            btnBorrar.TabIndex = 1;
            btnBorrar.Text = "Borrar";
            btnBorrar.UseVisualStyleBackColor = true;
            btnBorrar.Click += btnBorrar_Click;
            // 
            // btnOrdenar
            // 
            btnOrdenar.Location = new Point(196, 434);
            btnOrdenar.Name = "btnOrdenar";
            btnOrdenar.Size = new Size(86, 42);
            btnOrdenar.TabIndex = 2;
            btnOrdenar.Text = "Ordenar";
            btnOrdenar.UseVisualStyleBackColor = true;
            btnOrdenar.Click += btnOrdenar_Click;
            // 
            // btnFiltrar
            // 
            btnFiltrar.Location = new Point(288, 434);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(86, 42);
            btnFiltrar.TabIndex = 3;
            btnFiltrar.Text = "Filtrar";
            btnFiltrar.UseVisualStyleBackColor = true;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // btnExportar
            // 
            btnExportar.Location = new Point(380, 434);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(86, 42);
            btnExportar.TabIndex = 4;
            btnExportar.Text = "Exportar";
            btnExportar.UseVisualStyleBackColor = true;
            btnExportar.Click += btnExportar_Click_1;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 83);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(454, 319);
            dataGridView1.TabIndex = 5;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // cmbCategoria
            // 
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Items.AddRange(new object[] { "Hardaware", "Software", "Red y Conectividad", "Usuarios y Acceso", "Infraestructura" });
            cmbCategoria.Location = new Point(12, 30);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(100, 23);
            cmbCategoria.TabIndex = 11;
            // 
            // cmbUrgencia
            // 
            cmbUrgencia.FormattingEnabled = true;
            cmbUrgencia.Items.AddRange(new object[] { "Alta ", "Media ", "Baja" });
            cmbUrgencia.Location = new Point(242, 30);
            cmbUrgencia.Name = "cmbUrgencia";
            cmbUrgencia.Size = new Size(100, 23);
            cmbUrgencia.TabIndex = 15;
            // 
            // cmbUbicacion
            // 
            cmbUbicacion.FormattingEnabled = true;
            cmbUbicacion.Items.AddRange(new object[] { "B104", "B105", "A303", "B205" });
            cmbUbicacion.Location = new Point(127, 30);
            cmbUbicacion.Name = "cmbUbicacion";
            cmbUbicacion.Size = new Size(100, 23);
            cmbUbicacion.TabIndex = 16;
            cmbUbicacion.SelectedIndexChanged += cmbUbicacion_SelectedIndexChanged;
            // 
            // cmbOrdenar
            // 
            cmbOrdenar.FormattingEnabled = true;
            cmbOrdenar.Items.AddRange(new object[] { "Id", "Urgencia", "Fecha" });
            cmbOrdenar.Location = new Point(366, 30);
            cmbOrdenar.Name = "cmbOrdenar";
            cmbOrdenar.Size = new Size(100, 23);
            cmbOrdenar.TabIndex = 17;
            // 
            // lbCategoria
            // 
            lbCategoria.AutoSize = true;
            lbCategoria.Location = new Point(12, 13);
            lbCategoria.Name = "lbCategoria";
            lbCategoria.Size = new Size(58, 15);
            lbCategoria.TabIndex = 18;
            lbCategoria.Text = "Categoría";
            // 
            // lbUrgencia
            // 
            lbUrgencia.AutoSize = true;
            lbUrgencia.Location = new Point(242, 12);
            lbUrgencia.Name = "lbUrgencia";
            lbUrgencia.Size = new Size(54, 15);
            lbUrgencia.TabIndex = 19;
            lbUrgencia.Text = "Urgencia";
            // 
            // lbUbicacion
            // 
            lbUbicacion.AutoSize = true;
            lbUbicacion.Location = new Point(127, 13);
            lbUbicacion.Name = "lbUbicacion";
            lbUbicacion.Size = new Size(60, 15);
            lbUbicacion.TabIndex = 20;
            lbUbicacion.Text = "Ubicación";
            // 
            // lbOrdenar
            // 
            lbOrdenar.AutoSize = true;
            lbOrdenar.Location = new Point(366, 12);
            lbOrdenar.Name = "lbOrdenar";
            lbOrdenar.Size = new Size(80, 15);
            lbOrdenar.TabIndex = 23;
            lbOrdenar.Text = "Ordenar por...";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(477, 496);
            Controls.Add(lbOrdenar);
            Controls.Add(lbUbicacion);
            Controls.Add(lbUrgencia);
            Controls.Add(lbCategoria);
            Controls.Add(cmbOrdenar);
            Controls.Add(cmbUbicacion);
            Controls.Add(cmbUrgencia);
            Controls.Add(cmbCategoria);
            Controls.Add(dataGridView1);
            Controls.Add(btnExportar);
            Controls.Add(btnFiltrar);
            Controls.Add(btnOrdenar);
            Controls.Add(btnBorrar);
            Controls.Add(btnModificar);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnModificar;
        private Button btnBorrar;
        private Button btnOrdenar;
        private Button btnFiltrar;
        private Button btnExportar;
        private DataGridView dataGridView1;
        private ComboBox cmbCategoria;
        private ComboBox cmbUrgencia;
        private ComboBox cmbUbicacion;
        private ComboBox cmbOrdenar;
        private Label lbCategoria;
        private Label lbUrgencia;
        private Label lbUbicacion;
        private Label lbOrdenar;
    }
}
