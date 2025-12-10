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
            textBox3 = new TextBox();
            textBox1 = new TextBox();
            label4 = new Label();
            textBox2 = new TextBox();
            label2 = new Label();
            button1 = new Button();
            lBLnombre = new Label();
            button2 = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Gainsboro;
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(880, 565);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = Color.RosyBrown;
            panel2.Controls.Add(panel3);
            panel2.Location = new Point(212, 86);
            panel2.Name = "panel2";
            panel2.Size = new Size(425, 293);
            panel2.TabIndex = 2;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Linen;
            panel3.Controls.Add(button2);
            panel3.Controls.Add(textBox3);
            panel3.Controls.Add(textBox1);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(textBox2);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(button1);
            panel3.Controls.Add(lBLnombre);
            panel3.Location = new Point(20, 17);
            panel3.Name = "panel3";
            panel3.Size = new Size(391, 256);
            panel3.TabIndex = 1;
            panel3.Paint += panel3_Paint;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(139, 137);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(111, 23);
            textBox3.TabIndex = 12;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(139, 48);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(111, 23);
            textBox1.TabIndex = 11;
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
            // textBox2
            // 
            textBox2.Location = new Point(139, 94);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(111, 23);
            textBox2.TabIndex = 6;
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
            // button1
            // 
            button1.BackColor = SystemColors.GradientActiveCaption;
            button1.Location = new Point(17, 210);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 1;
            button1.Text = "Guardar";
            button1.UseVisualStyleBackColor = false;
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
            // button2
            // 
            button2.BackColor = SystemColors.GradientActiveCaption;
            button2.Location = new Point(289, 210);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 13;
            button2.Text = "Cancelar";
            button2.UseVisualStyleBackColor = false;
            // 
            // Guardaproducto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(880, 565);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Guardaproducto";
            Text = "Form7";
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
        private TextBox textBox2;
        private Label label2;
        private Button button1;
        private Label lBLnombre;
        private Label label4;
        private TextBox textBox3;
        private TextBox textBox1;
        private Button button2;
    }
}