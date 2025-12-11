using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace pryectult
{
    public partial class inventario : Form
    {
        public inventario()
        {
            InitializeComponent();
            dataGridView1.Rows.Add("1", "Coca Cola 2L", "50", "1800");
            dataGridView1.Rows.Add("2", "Cerveza Imperial", "100", "1200");
            dataGridView1.Rows.Add("3", "Papas Lays", "25", "850");
            dataGridView1.Rows.Add("4", "Jugo de Naranja", "30", "1100");

           
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }
        

        private void btneditar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow fila = dataGridView1.SelectedRows[0];

                
                string prod = fila.Cells[1].Value.ToString();
                string cant = fila.Cells[2].Value.ToString();
                string prec = fila.Cells[3].Value.ToString();

                Guardaproducto form = new Guardaproducto();
                form.CargarDatos(prod, cant, prec);

                if (form.ShowDialog() == DialogResult.OK)
                {
                    fila.Cells[1].Value = form.NombreProducto;
                    fila.Cells[2].Value = form.Cantidad;
                    fila.Cells[3].Value = form.Precio;
                }
            }
            else
            {
                MessageBox.Show("Selecciona un producto para editar.");
            }
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("¿Eliminar producto?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);
                }
            }
            else
            {
                MessageBox.Show("Selecciona un producto para borrar.");
            }
        }

        private void btncrear_Click(object sender, EventArgs e)
        {
            Guardaproducto form = new Guardaproducto();

            if (form.ShowDialog() == DialogResult.OK)
            {
                
                string id = (dataGridView1.Rows.Count + 1).ToString();

                
                dataGridView1.Rows.Add(id, form.NombreProducto, form.Cantidad, form.Precio);
            }
        }
    }
}
