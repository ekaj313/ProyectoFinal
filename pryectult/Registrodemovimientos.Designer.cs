namespace pryectult
{
    partial class Registrodemovimientos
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
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            button1 = new Button();
            textBox1 = new TextBox();
            comboBox1 = new ComboBox();
            label4 = new Label();
            label5 = new Label();
            contendirmoviemiento.SuspendLayout();
            plmovisombra.SuspendLayout();
            panel1.SuspendLayout();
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
            plmovisombra.Size = new Size(692, 377);
            plmovisombra.TabIndex = 0;
            // 
            // LBLmovientos
            // 
            LBLmovientos.AutoSize = true;
            LBLmovientos.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LBLmovientos.Location = new Point(16, 3);
            LBLmovientos.Name = "LBLmovientos";
            LBLmovientos.Size = new Size(184, 21);
            LBLmovientos.TabIndex = 1;
            LBLmovientos.Text = "Registro de movimientos";
            // 
            // panel1
            // 
            panel1.BackColor = Color.AliceBlue;
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(comboBox1);
            panel1.Location = new Point(21, 44);
            panel1.Name = "panel1";
            panel1.Size = new Size(656, 264);
            panel1.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(20, 53);
            label3.Name = "label3";
            label3.Size = new Size(145, 17);
            label3.TabIndex = 5;
            label3.Text = "Seleccionar productos :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(100, 122);
            label2.Name = "label2";
            label2.Size = new Size(65, 34);
            label2.TabIndex = 5;
            label2.Text = "cantidad :\r\n\r\n";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(421, 53);
            label1.Name = "label1";
            label1.Size = new Size(84, 17);
            label1.TabIndex = 4;
            label1.Text = "Stock actual :";
            label1.Click += label1_Click;
            // 
            // button1
            // 
            button1.Location = new Point(170, 211);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 2;
            button1.Text = "agregar";
            button1.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(180, 122);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 1;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(180, 53);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(233, 23);
            comboBox1.TabIndex = 0;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(43, 213);
            label4.Name = "label4";
            label4.Size = new Size(121, 17);
            label4.TabIndex = 6;
            label4.Text = "Agregar moviento :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(511, 56);
            label5.Name = "label5";
            label5.Size = new Size(38, 15);
            label5.TabIndex = 10;
            label5.Text = "label5";
            label5.Click += label5_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(880, 565);
            Controls.Add(contendirmoviemiento);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form3";
            Text = "Form3";
            contendirmoviemiento.ResumeLayout(false);
            plmovisombra.ResumeLayout(false);
            plmovisombra.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel contendirmoviemiento;
        private Panel plmovisombra;
        private Panel panel1;
        private Label LBLmovientos;
        private Button button1;
        private TextBox textBox1;
        private ComboBox comboBox1;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label label4;
        private Label label5;
    }
}