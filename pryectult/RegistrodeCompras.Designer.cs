namespace pryectult
{
    partial class RegistrodeCompras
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
            contendirmoviemiento = new Panel();
            plmovisombra = new Panel();
            LBLmovientos = new Label();
            panel1 = new Panel();
            btnborrar = new Button();
            btneditar = new Button();
            lblStock = new Label();
            dataGridView1 = new DataGridView();
            IDIMAGEN = new DataGridViewTextBoxColumn();
            clproducto = new DataGridViewTextBoxColumn();
            clcantidad = new DataGridViewTextBoxColumn();
            clprecio = new DataGridViewTextBoxColumn();
            label1 = new Label();
            cboproductos = new ComboBox();
            button1 = new Button();
            lblagregar = new Label();
            numcantidad = new NumericUpDown();
            contendirmoviemiento.SuspendLayout();
            plmovisombra.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numcantidad).BeginInit();
            SuspendLayout();
            // 
            // contendirmoviemiento
            // 
            contendirmoviemiento.BackColor = Color.Gainsboro;
            contendirmoviemiento.Controls.Add(plmovisombra);
            contendirmoviemiento.Dock = DockStyle.Fill;
            contendirmoviemiento.Location = new Point(0, 0);
            contendirmoviemiento.Name = "contendirmoviemiento";
            contendirmoviemiento.Size = new Size(880, 565);
            contendirmoviemiento.TabIndex = 0;
            // 
            // plmovisombra
            // 
            plmovisombra.BackColor = Color.LightSteelBlue;
            plmovisombra.Controls.Add(LBLmovientos);
            plmovisombra.Controls.Add(panel1);
            plmovisombra.Location = new Point(113, 60);
            plmovisombra.Name = "plmovisombra";
            plmovisombra.Size = new Size(692, 430);
            plmovisombra.TabIndex = 0;
            // 
            // LBLmovientos
            // 
            LBLmovientos.AutoSize = true;
            LBLmovientos.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LBLmovientos.Location = new Point(16, 3);
            LBLmovientos.Name = "LBLmovientos";
            LBLmovientos.Size = new Size(156, 21);
            LBLmovientos.TabIndex = 1;
            LBLmovientos.Text = "Registro de Compras";
            // 
            // panel1
            // 
            panel1.BackColor = Color.AliceBlue;
            panel1.Controls.Add(numcantidad);
            panel1.Controls.Add(btnborrar);
            panel1.Controls.Add(btneditar);
            panel1.Controls.Add(lblStock);
            panel1.Controls.Add(dataGridView1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(cboproductos);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(lblagregar);
            panel1.Location = new Point(21, 44);
            panel1.Name = "panel1";
            panel1.Size = new Size(656, 369);
            panel1.TabIndex = 0;
            // 
            // btnborrar
            // 
            btnborrar.Location = new Point(540, 332);
            btnborrar.Name = "btnborrar";
            btnborrar.Size = new Size(75, 23);
            btnborrar.TabIndex = 12;
            btnborrar.Text = "borrar";
            btnborrar.UseVisualStyleBackColor = true;
            btnborrar.Click += btnborrar_Click;
            // 
            // btneditar
            // 
            btneditar.Location = new Point(447, 332);
            btneditar.Name = "btneditar";
            btneditar.Size = new Size(75, 23);
            btneditar.TabIndex = 11;
            btneditar.Text = "Editar";
            btneditar.UseVisualStyleBackColor = true;
            btneditar.Click += btneditar_Click;
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Location = new Point(552, 296);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(13, 15);
            lblStock.TabIndex = 10;
            lblStock.Text = "0";
            lblStock.Click += label5_Click;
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
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { IDIMAGEN, clproducto, clcantidad, clprecio });
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Location = new Point(0, 1);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.ShowCellToolTips = false;
            dataGridView1.Size = new Size(656, 264);
            dataGridView1.TabIndex = 2;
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
            // clproducto
            // 
            clproducto.HeaderText = "producto";
            clproducto.Name = "clproducto";
            clproducto.ReadOnly = true;
            clproducto.Resizable = DataGridViewTriState.True;
            // 
            // clcantidad
            // 
            clcantidad.HeaderText = "Cantidad";
            clcantidad.Name = "clcantidad";
            clcantidad.ReadOnly = true;
            // 
            // clprecio
            // 
            clprecio.HeaderText = "Precio";
            clprecio.Name = "clprecio";
            clprecio.ReadOnly = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(447, 294);
            label1.Name = "label1";
            label1.Size = new Size(84, 17);
            label1.TabIndex = 4;
            label1.Text = "Stock actual :";
            label1.Click += label1_Click;
            // 
            // cboproductos
            // 
            cboproductos.FormattingEnabled = true;
            cboproductos.Location = new Point(23, 293);
            cboproductos.Name = "cboproductos";
            cboproductos.Size = new Size(233, 23);
            cboproductos.TabIndex = 0;
            cboproductos.Text = "Seleccionar productos :";
            cboproductos.SelectedIndexChanged += cboproductos_SelectedIndexChanged_1;
            // 
            // button1
            // 
            button1.Location = new Point(23, 332);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 2;
            button1.Text = "agregar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // lblagregar
            // 
            lblagregar.AutoSize = true;
            lblagregar.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblagregar.Location = new Point(23, 268);
            lblagregar.Name = "lblagregar";
            lblagregar.Size = new Size(113, 17);
            lblagregar.TabIndex = 6;
            lblagregar.Text = "Agregar Compras";
            // 
            // numcantidad
            // 
            numcantidad.Location = new Point(309, 294);
            numcantidad.Name = "numcantidad";
            numcantidad.Size = new Size(120, 23);
            numcantidad.TabIndex = 13;
            // 
            // RegistrodeCompras
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(880, 565);
            Controls.Add(contendirmoviemiento);
            FormBorderStyle = FormBorderStyle.None;
            Name = "RegistrodeCompras";
            Text = "Form3";
            contendirmoviemiento.ResumeLayout(false);
            plmovisombra.ResumeLayout(false);
            plmovisombra.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numcantidad).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel contendirmoviemiento;
        private Panel plmovisombra;
        private Panel panel1;
        private Label LBLmovientos;
        private Button button1;
        private ComboBox cboproductos;
        private Label label2;
        private Label label1;
        private Label lblagregar;
        private Label lblStock;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn IDIMAGEN;
        private DataGridViewTextBoxColumn clproducto;
        private DataGridViewTextBoxColumn clcantidad;
        private DataGridViewTextBoxColumn clprecio;
        private Button btnborrar;
        private Button btneditar;
        private NumericUpDown numcantidad;
    }
}