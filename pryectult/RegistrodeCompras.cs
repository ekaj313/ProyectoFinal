using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace pryectult
{
    public partial class RegistrodeCompras : Form
    {

        Dictionary<string, int> listaPrecios = new Dictionary<string, int>();


        Dictionary<string, int> listaStock = new Dictionary<string, int>();
        public RegistrodeCompras()
        {
            InitializeComponent();
            ConfigurarDatos();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
        }
        private void ConfigurarDatos()
        {
            
            listaPrecios.Add("Coca Cola 2L", 1800);
            listaPrecios.Add("Cerveza Imperial", 1200);
            listaPrecios.Add("Papas Lays", 850);
            listaPrecios.Add("Jugo de Naranja", 1100);

            
            listaStock.Add("Coca Cola 2L", 50);
            listaStock.Add("Cerveza Imperial", 100);
            listaStock.Add("Papas Lays", 25);
            listaStock.Add("Jugo de Naranja", 30);

           
            foreach (string prod in listaPrecios.Keys) cboproductos.Items.Add(prod);
        }

        private void cboProductos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboproductos.SelectedIndex != -1)
            {
                string productoSeleccionado = cboproductos.SelectedItem.ToString();

               
                if (listaStock.ContainsKey(productoSeleccionado))
                {
                    lblStock.Text = listaStock[productoSeleccionado].ToString();
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Validaciones básicas
            if (cboproductos.SelectedIndex == -1)
            {
                MessageBox.Show("Selecciona un producto.");
                return;
            }

            
            string producto = cboproductos.SelectedItem.ToString();
            int cantidad = (int)numcantidad.Value; 

           
            if (cantidad <= 0)
            {
                MessageBox.Show("La cantidad debe ser mayor a 0.");
                return;
            }

           
            int stockDisponible = listaStock[producto];

          
            if (cantidad > stockDisponible)
            {
                MessageBox.Show("¡No hay suficiente stock! Solo quedan " + stockDisponible + " unidades.");
                return; 
            }

           
            int precioUnit = listaPrecios[producto];
            int total = precioUnit * cantidad;

            string id = (dataGridView1.Rows.Count + 1).ToString();
            dataGridView1.Rows.Add(id, producto, cantidad, total);

            
            listaStock[producto] = stockDisponible - cantidad;

          
            lblStock.Text = listaStock[producto].ToString();

            MessageBox.Show("Compra realizada con éxito.");
        }
        private void cboproductos_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void btnborrar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
               
                if (MessageBox.Show("¿Eliminar esta compra?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);
                }
            }
            else
            {
                MessageBox.Show("Selecciona una fila completa para borrar (haz clic en la celda del lado izquierdo).");
            }
        }

        private void btneditar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow fila = dataGridView1.SelectedRows[0];

                if (btneditar.Text == "Guardar Cambios")
                {
                 
                    string producto = cboproductos.SelectedItem.ToString();
                    int cantidad = (int)numcantidad.Value;
                    int precioUnit = listaPrecios[producto];

                    fila.Cells[1].Value = producto;
                    fila.Cells[2].Value = cantidad;
                    fila.Cells[3].Value = cantidad * precioUnit; 

                    MessageBox.Show("Editado correctamente.");
                    btneditar.Text = "Editar"; 

                    cboproductos.SelectedIndex = -1;
                    numcantidad.Value = 1;
                }
                else
                {
                    
                    string prodTabla = fila.Cells[1].Value.ToString();
                    string cantTabla = fila.Cells[2].Value.ToString();

                    cboproductos.SelectedItem = prodTabla;
                    numcantidad.Value = decimal.Parse(cantTabla);

                   
                    btneditar.Text = "Guardar Cambios";
                    MessageBox.Show("Modifica los datos arriba y pulsa 'Guardar Cambios' de nuevo.");
                }
            }
            else
            {
                MessageBox.Show("Selecciona una fila para editar.");
            }
        }
    }

}
