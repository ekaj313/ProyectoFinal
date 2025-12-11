using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace pryectult
{
    public partial class creacionusuario : Form
    {
        int x, y;
        bool move = false;
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public creacionusuario()
        {
            InitializeComponent();
        }

        public void CargarDatos(string nombre, string apellido)
        {

            txtNombre.Text = nombre;
            txtApellido.Text = apellido;
        }
        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                MessageBox.Show("Por favor escribe el nombre y el apellido.");
                return;
            }


            this.Nombre = txtNombre.Text;
            this.Apellido = txtApellido.Text;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void contenedor_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void panel1_MouseUp(object sender, MouseEventArgs e)
        {
            move = false;
        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            move = true;
            x = e.X;
            y = e.Y;
        }

        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
            if (move)
            {
                this.SetDesktopLocation(MousePosition.X - x,
                    MousePosition.Y - y);

            }
        }
    }

}
