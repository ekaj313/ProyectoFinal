namespace pryectult
{
    partial class Guardaproducto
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
            panel2 = new Panel();
            panel3 = new Panel();
            btncancelar = new Button();
            txtprecio = new TextBox();
            txtproducto = new TextBox();
            label4 = new Label();
            txtcantidad = new TextBox();
            label2 = new Label();
            btnguardar = new Button();
            lBLnombre = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Gainsboro;
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(425, 293);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = Color.RosyBrown;
            panel2.Controls.Add(panel3);
            panel2.Location = new Point(0, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(425, 293);
            panel2.TabIndex = 2;
            panel2.MouseDown += panel2_MouseDown;
            panel2.MouseMove += panel2_MouseMove;
            panel2.MouseUp += panel2_MouseUp;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Linen;
            panel3.Controls.Add(btncancelar);
            panel3.Controls.Add(txtprecio);
            panel3.Controls.Add(txtproducto);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(txtcantidad);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(btnguardar);
            panel3.Controls.Add(lBLnombre);
            panel3.Location = new Point(20, 17);
            panel3.Name = "panel3";
            panel3.Size = new Size(391, 256);
            panel3.TabIndex = 1;
            panel3.Paint += panel3_Paint;
            // 
            // btncancelar
            // 
            btncancelar.BackColor = SystemColors.GradientActiveCaption;
            btncancelar.Location = new Point(289, 210);
            btncancelar.Name = "btncancelar";
            btncancelar.Size = new Size(75, 23);
            btncancelar.TabIndex = 13;
            btncancelar.Text = "Cancelar";
            btncancelar.UseVisualStyleBackColor = false;
            btncancelar.Click += button2_Click;
            // 
            // txtprecio
            // 
            txtprecio.Location = new Point(139, 137);
            txtprecio.Name = "txtprecio";
            txtprecio.Size = new Size(111, 23);
            txtprecio.TabIndex = 12;
            // 
            // txtproducto
            // 
            txtproducto.Location = new Point(139, 48);
            txtproducto.Name = "txtproducto";
            txtproducto.Size = new Size(111, 23);
            txtproducto.TabIndex = 11;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(19, 143);
            label4.Name = "label4";
            label4.Size = new Size(101, 17);
            label4.TabIndex = 10;
            label4.Text = "Precio Unitario :";
            // 
            // txtcantidad
            // 
            txtcantidad.Location = new Point(139, 94);
            txtcantidad.Name = "txtcantidad";
            txtcantidad.Size = new Size(111, 23);
            txtcantidad.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(53, 100);
            label2.Name = "label2";
            label2.Size = new Size(67, 17);
            label2.TabIndex = 4;
            label2.Text = "Cantidad :";
            // 
            // btnguardar
            // 
            btnguardar.BackColor = SystemColors.GradientActiveCaption;
            btnguardar.Location = new Point(17, 210);
            btnguardar.Name = "btnguardar";
            btnguardar.Size = new Size(75, 23);
            btnguardar.TabIndex = 1;
            btnguardar.Text = "Guardar";
            btnguardar.UseVisualStyleBackColor = false;
            btnguardar.Click += button1_Click;
            // 
            // lBLnombre
            // 
            lBLnombre.AutoSize = true;
            lBLnombre.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lBLnombre.Location = new Point(52, 54);
            lBLnombre.Name = "lBLnombre";
            lBLnombre.Size = new Size(68, 17);
            lBLnombre.TabIndex = 0;
            lBLnombre.Text = "Producto :";
            // 
            // Guardaproducto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(425, 293);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Location = new Point(212, 86);
            Name = "Guardaproducto";
            Text = "Form7";
            Load += Guardaproducto_Load;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private TextBox txtcantidad;
        private Label label2;
        private Button btnguardar;
        private Label lBLnombre;
        private Label label4;
        private TextBox txtprecio;
        private TextBox txtproducto;
        private Button btncancelar;
    }
}