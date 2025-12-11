namespace pryectult
{
    partial class creacionusuario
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
            contenedor = new Panel();
            panel1 = new Panel();
            panel2 = new Panel();
            button2 = new Button();
            txtApellido = new TextBox();
            txtNombre = new TextBox();
            label2 = new Label();
            button1 = new Button();
            lBLnombre = new Label();
            contenedor.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // contenedor
            // 
            contenedor.BackColor = Color.Gainsboro;
            contenedor.Controls.Add(panel1);
            contenedor.Dock = DockStyle.Fill;
            contenedor.Location = new Point(0, 0);
            contenedor.Name = "contenedor";
            contenedor.Size = new Size(382, 293);
            contenedor.TabIndex = 0;
            contenedor.Paint += contenedor_Paint;
            // 
            // panel1
            // 
            panel1.BackColor = Color.RosyBrown;
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(382, 293);
            panel1.TabIndex = 0;
            panel1.MouseDown += panel1_MouseDown;
            panel1.MouseMove += panel1_MouseMove;
            panel1.MouseUp += panel1_MouseUp;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Linen;
            panel2.Controls.Add(button2);
            panel2.Controls.Add(txtApellido);
            panel2.Controls.Add(txtNombre);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(lBLnombre);
            panel2.Location = new Point(20, 17);
            panel2.Name = "panel2";
            panel2.Size = new Size(343, 256);
            panel2.TabIndex = 1;
            panel2.Paint += panel2_Paint;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.GradientActiveCaption;
            button2.Location = new Point(252, 212);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 7;
            button2.Text = "Cancelar";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(125, 97);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(111, 23);
            txtApellido.TabIndex = 6;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(125, 60);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(111, 23);
            txtNombre.TabIndex = 5;
            txtNombre.TextChanged += textBox1_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(54, 100);
            label2.Name = "label2";
            label2.Size = new Size(63, 17);
            label2.TabIndex = 4;
            label2.Text = "Apellido :";
            // 
            // button1
            // 
            button1.BackColor = SystemColors.GradientActiveCaption;
            button1.Location = new Point(27, 212);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 1;
            button1.Text = "Guardar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // lBLnombre
            // 
            lBLnombre.AutoSize = true;
            lBLnombre.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lBLnombre.Location = new Point(54, 60);
            lBLnombre.Name = "lBLnombre";
            lBLnombre.Size = new Size(64, 17);
            lBLnombre.TabIndex = 0;
            lBLnombre.Text = "Nombre :";
            // 
            // creacionusuario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(382, 293);
            Controls.Add(contenedor);
            FormBorderStyle = FormBorderStyle.None;
            Name = "creacionusuario";
            Text = "Form5";
            contenedor.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel contenedor;
        private Panel panel1;
        private Panel panel2;
        private Label lBLnombre;
        private Label label2;
        private Button button1;
        private TextBox txtApellido;
        private TextBox txtNombre;
        private Button button2;
    }
}