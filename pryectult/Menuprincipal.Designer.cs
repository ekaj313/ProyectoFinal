namespace pryectult
{
    partial class Menuprincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Menuprincipal));
            barramenu = new Panel();
            btncerrar = new FontAwesome.Sharp.IconButton();
            btnexpandir = new FontAwesome.Sharp.IconButton();
            menuvertical = new Panel();
            btnsalir = new FontAwesome.Sharp.IconButton();
            btninventario = new FontAwesome.Sharp.IconButton();
            btnproductos = new FontAwesome.Sharp.IconButton();
            btnusuario = new FontAwesome.Sharp.IconButton();
            pictureBox1 = new PictureBox();
            panelcontenedor = new Panel();
            btnmenos = new FontAwesome.Sharp.IconButton();
            btnrestaurar = new FontAwesome.Sharp.IconButton();
            barramenu.SuspendLayout();
            menuvertical.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // barramenu
            // 
            barramenu.BackColor = Color.SteelBlue;
            barramenu.Controls.Add(btnrestaurar);
            barramenu.Controls.Add(btnmenos);
            barramenu.Controls.Add(btncerrar);
            barramenu.Controls.Add(btnexpandir);
            barramenu.Dock = DockStyle.Top;
            barramenu.Location = new Point(0, 0);
            barramenu.Name = "barramenu";
            barramenu.Size = new Size(1100, 35);
            barramenu.TabIndex = 0;
            barramenu.Paint += barramenu_Paint;
            barramenu.MouseDown += barramenu_MouseDown;
            barramenu.MouseMove += barramenu_MouseMove;
            barramenu.MouseUp += barramenu_MouseUp;
            // 
            // btncerrar
            // 
            btncerrar.IconChar = FontAwesome.Sharp.IconChar.X;
            btncerrar.IconColor = Color.Black;
            btncerrar.IconFont = FontAwesome.Sharp.IconFont.Solid;
            btncerrar.IconSize = 20;
            btncerrar.Location = new Point(1051, 6);
            btncerrar.Name = "btncerrar";
            btncerrar.Size = new Size(25, 23);
            btncerrar.TabIndex = 1;
            btncerrar.UseVisualStyleBackColor = true;
            btncerrar.Click += btncerrar_Click;
            // 
            // btnexpandir
            // 
            btnexpandir.IconChar = FontAwesome.Sharp.IconChar.Expand;
            btnexpandir.IconColor = Color.Black;
            btnexpandir.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnexpandir.IconSize = 20;
            btnexpandir.Location = new Point(1020, 6);
            btnexpandir.Name = "btnexpandir";
            btnexpandir.Size = new Size(25, 23);
            btnexpandir.TabIndex = 0;
            btnexpandir.UseVisualStyleBackColor = true;
            // 
            // menuvertical
            // 
            menuvertical.BackColor = SystemColors.ActiveCaption;
            menuvertical.Controls.Add(btnsalir);
            menuvertical.Controls.Add(btninventario);
            menuvertical.Controls.Add(btnproductos);
            menuvertical.Controls.Add(btnusuario);
            menuvertical.Controls.Add(pictureBox1);
            menuvertical.Dock = DockStyle.Left;
            menuvertical.Location = new Point(0, 35);
            menuvertical.Name = "menuvertical";
            menuvertical.Size = new Size(220, 565);
            menuvertical.TabIndex = 1;
            // 
            // btnsalir
            // 
            btnsalir.IconChar = FontAwesome.Sharp.IconChar.PersonRunning;
            btnsalir.IconColor = Color.Black;
            btnsalir.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnsalir.IconSize = 25;
            btnsalir.ImageAlign = ContentAlignment.MiddleLeft;
            btnsalir.Location = new Point(36, 471);
            btnsalir.Name = "btnsalir";
            btnsalir.Size = new Size(115, 33);
            btnsalir.TabIndex = 5;
            btnsalir.Text = "SALIR";
            btnsalir.UseVisualStyleBackColor = true;
            btnsalir.Click += btnsalir_Click;
            // 
            // btninventario
            // 
            btninventario.IconChar = FontAwesome.Sharp.IconChar.Box;
            btninventario.IconColor = Color.Black;
            btninventario.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btninventario.IconSize = 25;
            btninventario.ImageAlign = ContentAlignment.MiddleLeft;
            btninventario.Location = new Point(36, 277);
            btninventario.Name = "btninventario";
            btninventario.Size = new Size(126, 33);
            btninventario.TabIndex = 4;
            btninventario.Text = "INVENTARIO";
            btninventario.UseVisualStyleBackColor = true;
            btninventario.Click += btninventario_Click;
            // 
            // btnproductos
            // 
            btnproductos.IconChar = FontAwesome.Sharp.IconChar.Shopify;
            btnproductos.IconColor = Color.Black;
            btnproductos.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnproductos.IconSize = 25;
            btnproductos.ImageAlign = ContentAlignment.MiddleLeft;
            btnproductos.Location = new Point(36, 220);
            btnproductos.Name = "btnproductos";
            btnproductos.Size = new Size(126, 33);
            btnproductos.TabIndex = 3;
            btnproductos.Text = "COMPRAS";
            btnproductos.UseVisualStyleBackColor = true;
            btnproductos.Click += btnproductos_Click;
            // 
            // btnusuario
            // 
            btnusuario.IconChar = FontAwesome.Sharp.IconChar.User;
            btnusuario.IconColor = Color.Black;
            btnusuario.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnusuario.IconSize = 25;
            btnusuario.ImageAlign = ContentAlignment.MiddleLeft;
            btnusuario.Location = new Point(36, 164);
            btnusuario.Name = "btnusuario";
            btnusuario.Size = new Size(126, 33);
            btnusuario.TabIndex = 2;
            btnusuario.Text = "USUARIOS";
            btnusuario.UseVisualStyleBackColor = true;
            btnusuario.Click += btnusuario_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = SystemColors.ActiveCaption;
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(36, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(138, 123);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panelcontenedor
            // 
            panelcontenedor.BackColor = Color.Transparent;
            panelcontenedor.BackgroundImageLayout = ImageLayout.Stretch;
            panelcontenedor.Dock = DockStyle.Fill;
            panelcontenedor.Location = new Point(220, 35);
            panelcontenedor.Name = "panelcontenedor";
            panelcontenedor.Size = new Size(880, 565);
            panelcontenedor.TabIndex = 2;
            panelcontenedor.Paint += panelcontenedor_Paint;
            // 
            // btnmenos
            // 
            btnmenos.IconChar = FontAwesome.Sharp.IconChar.LessThanEqual;
            btnmenos.IconColor = Color.Black;
            btnmenos.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnmenos.IconSize = 20;
            btnmenos.Location = new Point(989, 6);
            btnmenos.Name = "btnmenos";
            btnmenos.Size = new Size(25, 23);
            btnmenos.TabIndex = 2;
            btnmenos.UseVisualStyleBackColor = true;
            // 
            // btnrestaurar
            // 
            btnrestaurar.IconChar = FontAwesome.Sharp.IconChar.Square;
            btnrestaurar.IconColor = Color.Black;
            btnrestaurar.IconFont = FontAwesome.Sharp.IconFont.Regular;
            btnrestaurar.IconSize = 20;
            btnrestaurar.Location = new Point(959, 6);
            btnrestaurar.Name = "btnrestaurar";
            btnrestaurar.Size = new Size(24, 23);
            btnrestaurar.TabIndex = 3;
            btnrestaurar.UseVisualStyleBackColor = true;
            // 
            // Menuprincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 600);
            Controls.Add(panelcontenedor);
            Controls.Add(menuvertical);
            Controls.Add(barramenu);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Menuprincipal";
            Text = "Form1";
            barramenu.ResumeLayout(false);
            menuvertical.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel barramenu;
        private Panel menuvertical;
        private Panel panelcontenedor;
        private PictureBox pictureBox1;
        private FontAwesome.Sharp.IconButton btnusuario;
        private FontAwesome.Sharp.IconButton btnsalir;
        private FontAwesome.Sharp.IconButton btninventario;
        private FontAwesome.Sharp.IconButton btnproductos;
        private FontAwesome.Sharp.IconButton btnexpandir;
        private FontAwesome.Sharp.IconButton btncerrar;
        private FontAwesome.Sharp.IconButton btnmenos;
        private FontAwesome.Sharp.IconButton btnrestaurar;
    }
}
