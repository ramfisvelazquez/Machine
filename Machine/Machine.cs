using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Machine
{
    public partial class Machine : Form
    {
        private ProductoRepository repo = new ProductoRepository();
        private VentaService ventaService = new VentaService();
        private string productoSeleccionado = "";
        private decimal saldo = 0;

        // Carpeta de recursos dentro del proyecto
        private string rutaRecursosProyecto = Path.Combine(Application.StartupPath, "Resources");

        // Carpeta absoluta en tu PC
        private string rutaRecursosPC = @"C:\Users\Usuario\source\repos\Machine\Machine\Resources";

        public Machine()
        {
            InitializeComponent();
        }

        private void pbProducto_Click(object sender, EventArgs e) { }
        private void lblProducto_Click(object sender, EventArgs e) { }
        private void lblPrecio_Click(object sender, EventArgs e) { }
        private void lblId_Click(object sender, EventArgs e) { }
        private void progressBar1_Click(object sender, EventArgs e) { }
        private void pbEntrega_Click(object sender, EventArgs e) { }
        private void lblError_Click(object sender, EventArgs e) { }
        private void lblChange_Click(object sender, EventArgs e) { }
        private void txtBalance_TextChanged(object sender, EventArgs e) { }
        private void timer1_Tick(object sender, EventArgs e) { }

        // Botones numéricos
        private void button1_Click(object sender, EventArgs e) { productoSeleccionado += "1"; lblId.Text = productoSeleccionado; }
        private void button2_Click(object sender, EventArgs e) { productoSeleccionado += "2"; lblId.Text = productoSeleccionado; }
        private void button3_Click(object sender, EventArgs e) { productoSeleccionado += "3"; lblId.Text = productoSeleccionado; }
        private void button4_Click(object sender, EventArgs e) { productoSeleccionado += "4"; lblId.Text = productoSeleccionado; }
        private void button5_Click(object sender, EventArgs e) { productoSeleccionado += "5"; lblId.Text = productoSeleccionado; }
        private void button6_Click(object sender, EventArgs e) { productoSeleccionado += "6"; lblId.Text = productoSeleccionado; }
        private void button7_Click(object sender, EventArgs e) { productoSeleccionado += "7"; lblId.Text = productoSeleccionado; }
        private void button8_Click(object sender, EventArgs e) { productoSeleccionado += "8"; lblId.Text = productoSeleccionado; }
        private void button9_Click(object sender, EventArgs e) { productoSeleccionado += "9"; lblId.Text = productoSeleccionado; }
        private void button11_Click(object sender, EventArgs e) { productoSeleccionado += "0"; lblId.Text = productoSeleccionado; }

        private void btnBackspace_Click(object sender, EventArgs e)
        {
            if (productoSeleccionado.Length > 0)
            {
                productoSeleccionado = productoSeleccionado.Substring(0, productoSeleccionado.Length - 1);
                lblId.Text = productoSeleccionado;
            }
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            if (int.TryParse(productoSeleccionado, out int productoId))
            {
                var producto = repo.ObtenerTodos().Find(p => p.Id == productoId);

                if (producto != null)
                {
                    lblProducto.Text = producto.Nombre;
                    lblPrecio.Text = producto.Precio.ToString("C");

                    // Mostrar imagen del producto desde las dos rutas posibles
                    string rutaImagenProyecto = Path.Combine(rutaRecursosProyecto, producto.Imagen);
                    string rutaImagenPC = Path.Combine(rutaRecursosPC, producto.Imagen);

                    if (File.Exists(rutaImagenProyecto))
                    {
                        pbProducto.Image = Image.FromFile(rutaImagenProyecto);
                        pbProducto.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                    else if (File.Exists(rutaImagenPC))
                    {
                        pbProducto.Image = Image.FromFile(rutaImagenPC);
                        pbProducto.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                    else
                    {
                        pbProducto.Image = null;
                        lblError.Text = "Imagen no encontrada: " + producto.Imagen;
                    }

                    if (saldo >= producto.Precio)
                    {
                        try
                        {
                            decimal total = ventaService.VenderProducto(productoId, 1);
                            pbEntrega.BackColor = Color.Green;

                            decimal cambio = saldo - producto.Precio;
                            lblChange.Text = cambio.ToString("C");

                            saldo = 0;
                            lblError.Text = "";
                        }
                        catch (Exception ex)
                        {
                            pbEntrega.BackColor = Color.Red;
                            lblError.Text = ex.Message;
                        }
                    }
                    else
                    {
                        pbEntrega.BackColor = Color.Red;
                        lblError.Text = "Saldo insuficiente";
                    }
                }
                else
                {
                    lblError.Text = "Producto no encontrado";
                }
            }
            else
            {
                lblError.Text = "Código inválido";
            }

            productoSeleccionado = "";
            lblId.Text = "";
        }

        private void btnEnterBalance_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtBalance.Text, out decimal monto))
            {
                saldo += monto;
                lblError.Text = "";
                lblChange.Text = "0";
            }
            else
            {
                lblError.Text = "Monto inválido";
            }
        }

        private void btnInventario_Click(object sender, EventArgs e)
        {
            Inventario inv = new Inventario();
            inv.Show();
            this.Hide();
        }
    }
}
