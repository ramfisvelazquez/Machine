using System;
using System.Linq;

namespace Machine
{
    public class VentaService
    {
        private readonly ProductoRepository productoRepo;

        public VentaService()
        {
            productoRepo = new ProductoRepository();
        }

        public decimal VenderProducto(int idProducto, int cantidad)
        {
            var productos = productoRepo.ObtenerTodos();
            var producto = productos.FirstOrDefault(p => p.Id == idProducto);

            if (producto == null)
                throw new Exception("Producto no encontrado.");

            if (producto.Stock < cantidad)
                throw new Exception("Stock insuficiente.");

            decimal total = producto.Precio * cantidad;

            productoRepo.ActualizarStock(producto.Id, producto.Stock - cantidad);

            return total;
        }
    }
}
