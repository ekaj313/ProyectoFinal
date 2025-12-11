using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace pryectult
{
    public partial class Guardaproducto : Form
    {
        int x, y;
        bool move = false;
        public string NombreProducto { get; set; }
        public string Cantidad { get; set; }
        public string Precio { get; set; }

        public Guardaproducto()
        {
            InitializeComponent();
        }

        public void CargarDatos(string producto, string cantidad, string precio)
        {

            txtproducto.Text = producto;
            txtcantidad.Text = cantidad;
            txtprecio.Text = precio;
        }
        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtproducto.Text) ||
                string.IsNullOrWhiteSpace(txtcantidad.Text) ||
                string.IsNullOrWhiteSpace(txtprecio.Text))
            {
                MessageBox.Show("Por favor complete todos los campos.");
                return;
            }

            this.NombreProducto = txtproducto.Text;
            this.Cantidad = txtcantidad.Text;
            this.Precio = txtprecio.Text;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void Guardaproducto_Load(object sender, EventArgs e)
        {

        }

        private void panel2_MouseUp(object sender, MouseEventArgs e)
        {
            move = false;
        }

        private void panel2_MouseDown(object sender, MouseEventArgs e)
        {
            move = true;
            x = e.X;
            y = e.Y;
        }

        private void panel2_MouseMove(object sender, MouseEventArgs e)
        {
            if (move)
            {
                this.SetDesktopLocation(MousePosition.X - x,
                    MousePosition.Y - y);

            }
        }
    }

}
