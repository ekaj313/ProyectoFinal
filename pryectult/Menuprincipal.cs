namespace pryectult
{
    public partial class Menuprincipal : Form
    {
        int x, y;
        bool move = false;
        public Menuprincipal()
        {
            InitializeComponent();
        }
        private void AbrirFormulario(Form formularioHijo)
        {
            panelcontenedor.Controls.Clear();
            formularioHijo.TopLevel = false;
            formularioHijo.FormBorderStyle = FormBorderStyle.None;
            formularioHijo.Dock = DockStyle.Fill;
            panelcontenedor.Controls.Add(formularioHijo);
            formularioHijo.Show();
        }
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void contenedorsombra_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lbllistadeusuarios_Click(object sender, EventArgs e)
        {

        }

        private void btnusuario_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new Listadeusuarios());
        }

        private void panelcontenedor_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnproductos_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new RegistrodeCompras());
        }

        private void btninventario_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new inventario());
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void barramenu_Paint(object sender, PaintEventArgs e)
        {

        }

        private void barramenu_MouseUp(object sender, MouseEventArgs e)
        {
            move = false;
        }

        private void barramenu_MouseDown(object sender, MouseEventArgs e)
        {
            move = true;
            x = e.X;
            y = e.Y;
        }

        private void barramenu_MouseMove(object sender, MouseEventArgs e)
        {
            if (move)
            {
                this.SetDesktopLocation(MousePosition.X - x,
                    MousePosition.Y - y);

            }
        }

        private void btncerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
