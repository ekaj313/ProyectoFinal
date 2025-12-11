using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace pryectult
{
    public partial class Listadeusuarios : Form
    {
        public Listadeusuarios()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DialogResult pregunta = MessageBox.Show("¿Seguro que desea eliminar este usuario?", "Confirmar", MessageBoxButtons.YesNo);

                if (pregunta == DialogResult.Yes)
                {
                    
                    dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);
                }
            }
            else
            {
                MessageBox.Show("Seleccione un usuario para eliminar.");
            }
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnagregar_Click(object sender, EventArgs e)
        {
            
            creacionusuario formCrear = new creacionusuario();

            
            if (formCrear.ShowDialog() == DialogResult.OK)
            {
                
                string id = (dataGridView1.Rows.Count + 1).ToString();

                
                dataGridView1.Rows.Add(id, formCrear.Nombre, formCrear.Apellido);
            }
        }

        private void btneditar_Click(object sender, EventArgs e)
        {
            
            if (dataGridView1.SelectedRows.Count > 0)
            {
                
                DataGridViewRow fila = dataGridView1.SelectedRows[0];

                
                string nombreActual = fila.Cells[1].Value.ToString();
                string apellidoActual = fila.Cells[2].Value.ToString();

                
                creacionusuario formEditar = new creacionusuario();

                
                formEditar.CargarDatos(nombreActual, apellidoActual);

                if (formEditar.ShowDialog() == DialogResult.OK)
                {
                    fila.Cells[1].Value = formEditar.Nombre;
                    fila.Cells[2].Value = formEditar.Apellido;
                }
            }
            else
            {
                MessageBox.Show("Seleccione un usuario para editar.");
            }
        }
    }
}
