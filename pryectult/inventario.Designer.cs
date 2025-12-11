namespace pryectult
{
    partial class inventario
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            contenedorsombra = new Panel();
            btneditar = new Button();
            btnBorrar = new Button();
            dataGridView1 = new DataGridView();
            IDIMAGEN = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            clapellido = new DataGridViewTextBoxColumn();
            Preciounitario = new DataGridViewTextBoxColumn();
            btncrear = new Button();
            lbllistadeusuarios = new Label();
            panel1.SuspendLayout();
            contenedorsombra.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Gainsboro;
            panel1.Controls.Add(contenedorsombra);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(880, 565);
            panel1.TabIndex = 0;
            // 
            // contenedorsombra
            // 
            contenedorsombra.BackColor = Color.LightSteelBlue;
            contenedorsombra.Controls.Add(btneditar);
            contenedorsombra.Controls.Add(btnBorrar);
            contenedorsombra.Controls.Add(dataGridView1);
            contenedorsombra.Controls.Add(btncrear);
            contenedorsombra.Controls.Add(lbllistadeusuarios);
            contenedorsombra.Location = new Point(113, 60);
            contenedorsombra.Name = "contenedorsombra";
            contenedorsombra.Size = new Size(692, 377);
            contenedorsombra.TabIndex = 5;
            // 
            // btneditar
            // 
            btneditar.Location = new Point(440, 314);
            btneditar.Name = "btneditar";
            btneditar.Size = new Size(75, 23);
            btneditar.TabIndex = 2;
            btneditar.Text = "Editar";
            btneditar.UseVisualStyleBackColor = true;
            btneditar.Click += btneditar_Click;
            // 
            // btnBorrar
            // 
            btnBorrar.Location = new Point(531, 314);
            btnBorrar.Name = "btnBorrar";
            btnBorrar.Size = new Size(75, 23);
            btnBorrar.TabIndex = 3;
            btnBorrar.Text = "Borrar";
            btnBorrar.UseVisualStyleBackColor = true;
            btnBorrar.Click += btnBorrar_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = SystemColors.Control;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersHeight = 30;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { IDIMAGEN, Column1, clapellido, Preciounitario });
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Location = new Point(21, 44);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.ShowCellToolTips = false;
            dataGridView1.Size = new Size(656, 264);
            dataGridView1.TabIndex = 1;
            // 
            // IDIMAGEN
            // 
            IDIMAGEN.HeaderText = "ID";
            IDIMAGEN.Name = "IDIMAGEN";
            IDIMAGEN.ReadOnly = true;
            IDIMAGEN.Resizable = DataGridViewTriState.True;
            IDIMAGEN.SortMode = DataGridViewColumnSortMode.NotSortable;
            IDIMAGEN.ToolTipText = "id";
            // 
            // Column1
            // 
            Column1.HeaderText = "Producto";
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            Column1.Resizable = DataGridViewTriState.True;
            Column1.ToolTipText = "Nombre Completo";
            // 
            // clapellido
            // 
            clapellido.HeaderText = "cantidad";
            clapellido.Name = "clapellido";
            clapellido.ReadOnly = true;
            // 
            // Preciounitario
            // 
            Preciounitario.HeaderText = "Precio unitario";
            Preciounitario.Name = "Preciounitario";
            Preciounitario.ReadOnly = true;
            // 
            // btncrear
            // 
            btncrear.Location = new Point(56, 314);
            btncrear.Name = "btncrear";
            btncrear.Size = new Size(75, 23);
            btncrear.TabIndex = 1;
            btncrear.Text = "Agregar";
            btncrear.UseVisualStyleBackColor = true;
            btncrear.Click += btncrear_Click;
            // 
            // lbllistadeusuarios
            // 
            lbllistadeusuarios.AutoSize = true;
            lbllistadeusuarios.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbllistadeusuarios.Location = new Point(21, 0);
            lbllistadeusuarios.Name = "lbllistadeusuarios";
            lbllistadeusuarios.Size = new Size(80, 21);
            lbllistadeusuarios.TabIndex = 0;
            lbllistadeusuarios.Text = "Inventario";
            // 
            // inventario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(880, 565);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "inventario";
            Text = "Form4";
            panel1.ResumeLayout(false);
            contenedorsombra.ResumeLayout(false);
            contenedorsombra.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel contenedorsombra;
        private Button btneditar;
        private Button btnBorrar;
        private DataGridView dataGridView1;
        private Button btncrear;
        private Label lbllistadeusuarios;
        private DataGridViewTextBoxColumn IDIMAGEN;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn clapellido;
        private DataGridViewTextBoxColumn Preciounitario;
    }
}