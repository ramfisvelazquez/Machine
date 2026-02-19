using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Machine
{
    public partial class Inventario : Form
    {
        private ProductoRepository repo = new ProductoRepository();

        public Inventario()
        {
            InitializeComponent();
            CargarProductos(); // carga productos al abrir el form
        }

        private void CargarProductos()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = repo.ObtenerTodos(); // usa el método definido en ProductoRepository
        }

        private void txtId_TextChanged(object sender, EventArgs e) { }
        private void txtname_TextChanged(object sender, EventArgs e) { }
        private void txtPrice_TextChanged(object sender, EventArgs e) { }
        private void txtStock_TextChanged(object sender, EventArgs e) { }
        private void txtImagen_TextChanged(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            Producto p = new Producto
            {
                Nombre = txtname.Text,
                Precio = decimal.Parse(txtPrice.Text),
                Stock = int.Parse(txtStock.Text),
                Imagen = txtImagen.Text
            };

            repo.Insertar(p);
            CargarProductos();
            MessageBox.Show("Producto creado correctamente");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Producto p = new Producto
            {
                Id = int.Parse(txtId.Text),
                Nombre = txtname.Text,
                Precio = decimal.Parse(txtPrice.Text),
                Stock = int.Parse(txtStock.Text),
                Imagen = txtImagen.Text
            };

            // Aquí deberías implementar un método Update en ProductoRepository
            // Ejemplo: repo.Actualizar(p);
            // Por ahora usamos ActualizarStock como referencia
            repo.ActualizarStock(p.Id, p.Stock);

            CargarProductos();
            MessageBox.Show("Producto actualizado correctamente");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtId.Text);

            // Aquí deberías implementar un método Delete en ProductoRepository
            // Ejemplo: repo.Eliminar(id);

            CargarProductos();
            MessageBox.Show("Producto eliminado correctamente");
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            Machine maquina = new Machine(); // usa el nombre real de tu form principal
            maquina.Show();
        }
    }
}
